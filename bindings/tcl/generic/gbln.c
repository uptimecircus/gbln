/*
 * GBLN Tcl Extension - Main Entry Point
 * 
 * Copyright 2025 Vivian Voss
 * SPDX-License-Identifier: Apache-2.0
 * 
 * Initialises the GBLN Tcl extension and loads the C FFI library.
 */

#include "gbln.h"
#include <stdio.h>

/* Global FFI instance */
GblnFfi* g_ffi = NULL;

/*
 * Platform detection helper
 */
static const char* Gbln_GetPlatformLibPath(void) {
    static char lib_path[512];
    const char* base_path = "../../core/ffi/libs/";
    
#if defined(__ANDROID__)
    #if defined(__aarch64__)
        snprintf(lib_path, sizeof(lib_path), "%sandroid-arm64/libgbln.so", base_path);
    #elif defined(__x86_64__)
        snprintf(lib_path, sizeof(lib_path), "%sandroid-x64/libgbln.so", base_path);
    #else
        return NULL; /* Unsupported Android architecture */
    #endif
#elif defined(__linux__)
    #if defined(__x86_64__) || defined(__amd64__)
        snprintf(lib_path, sizeof(lib_path), "%slinux-x64/libgbln.so", base_path);
    #elif defined(__aarch64__) || defined(__arm64__)
        snprintf(lib_path, sizeof(lib_path), "%slinux-arm64/libgbln.so", base_path);
    #else
        return NULL; /* Unsupported Linux architecture */
    #endif
#elif defined(__FreeBSD__)
    #if defined(__x86_64__) || defined(__amd64__)
        snprintf(lib_path, sizeof(lib_path), "%sfreebsd-x64/libgbln.so", base_path);
    #elif defined(__aarch64__) || defined(__arm64__)
        snprintf(lib_path, sizeof(lib_path), "%sfreebsd-arm64/libgbln.so", base_path);
    #else
        return NULL; /* Unsupported FreeBSD architecture */
    #endif
#elif defined(__APPLE__)
    #if defined(__arm64__) || defined(__aarch64__)
        snprintf(lib_path, sizeof(lib_path), "%smacos-arm64/libgbln.dylib", base_path);
    #else
        return NULL; /* Only ARM64 macOS is supported */
    #endif
#elif defined(_WIN32) || defined(_WIN64)
    #if defined(_WIN64)
        snprintf(lib_path, sizeof(lib_path), "%swindows-x64/gbln.dll", base_path);
    #else
        return NULL; /* Only x64 Windows is supported */
    #endif
#else
    return NULL; /* Unsupported platform */
#endif
    
    return lib_path;
}

/*
 * Load the C FFI library and initialise function pointers
 */
int Gbln_LoadLibrary(Tcl_Interp* interp) {
    const char* lib_path = Gbln_GetPlatformLibPath();
    
    if (lib_path == NULL) {
        Tcl_SetResult(interp, "Unsupported platform for GBLN", TCL_STATIC);
        return TCL_ERROR;
    }
    
    /* Allocate FFI structure */
    g_ffi = (GblnFfi*)malloc(sizeof(GblnFfi));
    if (g_ffi == NULL) {
        Tcl_SetResult(interp, "Failed to allocate memory for FFI", TCL_STATIC);
        return TCL_ERROR;
    }
    
    /* Load library */
    g_ffi->lib_handle = GBLN_LOAD_LIB(lib_path);
    if (g_ffi->lib_handle == NULL) {
        char error_msg[256];
        snprintf(error_msg, sizeof(error_msg), "Failed to load GBLN library from: %s", lib_path);
        Tcl_SetResult(interp, error_msg, TCL_VOLATILE);
        free(g_ffi);
        g_ffi = NULL;
        return TCL_ERROR;
    }
    
    /* Load function pointers */
    #define LOAD_FUNC(name) \
        g_ffi->name = (gbln_##name##_fn)GBLN_GET_PROC(g_ffi->lib_handle, "gbln_" #name); \
        if (g_ffi->name == NULL) { \
            Tcl_SetResult(interp, "Failed to load function: gbln_" #name, TCL_STATIC); \
            GBLN_FREE_LIB(g_ffi->lib_handle); \
            free(g_ffi); \
            g_ffi = NULL; \
            return TCL_ERROR; \
        }
    
    LOAD_FUNC(parse)
    LOAD_FUNC(parse_file)
    LOAD_FUNC(to_string)
    LOAD_FUNC(to_string_pretty)
    LOAD_FUNC(free_value)
    LOAD_FUNC(free_string)
    LOAD_FUNC(value_type)
    
    LOAD_FUNC(as_i8)
    LOAD_FUNC(as_i16)
    LOAD_FUNC(as_i32)
    LOAD_FUNC(as_i64)
    LOAD_FUNC(as_u8)
    LOAD_FUNC(as_u16)
    LOAD_FUNC(as_u32)
    LOAD_FUNC(as_u64)
    LOAD_FUNC(as_f32)
    LOAD_FUNC(as_f64)
    LOAD_FUNC(as_string)
    LOAD_FUNC(as_bool)
    
    LOAD_FUNC(object_keys)
    LOAD_FUNC(object_get)
    LOAD_FUNC(free_keys)
    
    LOAD_FUNC(array_len)
    LOAD_FUNC(array_get)
    
    LOAD_FUNC(new_i8)
    LOAD_FUNC(new_i16)
    LOAD_FUNC(new_i32)
    LOAD_FUNC(new_i64)
    LOAD_FUNC(new_u8)
    LOAD_FUNC(new_u16)
    LOAD_FUNC(new_u32)
    LOAD_FUNC(new_u64)
    LOAD_FUNC(new_f32)
    LOAD_FUNC(new_f64)
    LOAD_FUNC(new_string)
    LOAD_FUNC(new_bool)
    LOAD_FUNC(new_null)
    LOAD_FUNC(new_object)
    LOAD_FUNC(new_array)
    
    LOAD_FUNC(object_set)
    LOAD_FUNC(array_push)
    
    LOAD_FUNC(config_new)
    LOAD_FUNC(config_free)
    LOAD_FUNC(config_set_compression)
    LOAD_FUNC(config_get_compression)
    
    LOAD_FUNC(write_io)
    LOAD_FUNC(read_io)
    
    LOAD_FUNC(get_error_message)
    
    #undef LOAD_FUNC
    
    return TCL_OK;
}

/*
 * Unload the C FFI library
 */
void Gbln_UnloadLibrary(void) {
    if (g_ffi != NULL) {
        if (g_ffi->lib_handle != NULL) {
            GBLN_FREE_LIB(g_ffi->lib_handle);
        }
        free(g_ffi);
        g_ffi = NULL;
    }
}

/*
 * Extension initialisation (called when package is loaded)
 */
int DLLEXPORT Gbln_Init(Tcl_Interp* interp) {
    /* Require the Tcl it was built against: 8.6 or later */
    if (Tcl_InitStubs(interp, TCL_VERSION, 0) == NULL) {
        return TCL_ERROR;
    }
    
    /* Load C FFI library */
    if (Gbln_LoadLibrary(interp) != TCL_OK) {
        return TCL_ERROR;
    }
    
    /* Register commands */
    Tcl_CreateObjCommand(interp, "::gbln::parse", Gbln_ParseCmd, NULL, NULL);
    Tcl_CreateObjCommand(interp, "::gbln::parse_file", Gbln_ParseFileCmd, NULL, NULL);
    Tcl_CreateObjCommand(interp, "::gbln::to_string", Gbln_ToStringCmd, NULL, NULL);
    Tcl_CreateObjCommand(interp, "::gbln::to_string_pretty", Gbln_ToStringPrettyCmd, NULL, NULL);
    Tcl_CreateObjCommand(interp, "::gbln::write_io", Gbln_WriteIoCmd, NULL, NULL);
    Tcl_CreateObjCommand(interp, "::gbln::read_io", Gbln_ReadIoCmd, NULL, NULL);
    Tcl_CreateObjCommand(interp, "::gbln::config", Gbln_ConfigCmd, NULL, NULL);
    
    /* Provide the package */
    if (Tcl_PkgProvide(interp, "gbln", "0.10.1") != TCL_OK) {
        return TCL_ERROR;
    }
    
    return TCL_OK;
}

/*
 * Safe interpreter initialisation (no file I/O commands)
 */
int DLLEXPORT Gbln_SafeInit(Tcl_Interp* interp) {
    /* Require the Tcl it was built against: 8.6 or later */
    if (Tcl_InitStubs(interp, TCL_VERSION, 0) == NULL) {
        return TCL_ERROR;
    }
    
    /* Load C FFI library */
    if (Gbln_LoadLibrary(interp) != TCL_OK) {
        return TCL_ERROR;
    }
    
    /* Register safe commands (no file I/O) */
    Tcl_CreateObjCommand(interp, "::gbln::parse", Gbln_ParseCmd, NULL, NULL);
    Tcl_CreateObjCommand(interp, "::gbln::to_string", Gbln_ToStringCmd, NULL, NULL);
    Tcl_CreateObjCommand(interp, "::gbln::to_string_pretty", Gbln_ToStringPrettyCmd, NULL, NULL);
    Tcl_CreateObjCommand(interp, "::gbln::config", Gbln_ConfigCmd, NULL, NULL);
    
    /* Provide the package */
    if (Tcl_PkgProvide(interp, "gbln", "0.10.1") != TCL_OK) {
        return TCL_ERROR;
    }
    
    return TCL_OK;
}

/*
 * Extension unload (cleanup)
 */
int DLLEXPORT Gbln_Unload(Tcl_Interp* interp, int flags) {
    Gbln_UnloadLibrary();
    return TCL_OK;
}
