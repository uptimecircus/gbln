/*
 * GBLN Tcl Extension - Command Implementations
 * 
 * Copyright 2025 Vivian Voss
 * SPDX-License-Identifier: Apache-2.0
 * 
 * Implements Tcl commands for parsing, serialising, and I/O operations.
 */

#include "gbln.h"

/*
 * ::gbln::parse - Parse GBLN string
 * 
 * Usage: ::gbln::parse $gbln_string
 * Returns: Tcl dict/list representing the parsed value
 */
int Gbln_ParseCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]) {
    if (objc != 2) {
        Tcl_WrongNumArgs(interp, 1, objv, "gbln_string");
        return TCL_ERROR;
    }
    
    const char* input = Tcl_GetString(objv[1]);
    
    GblnValue value;
    int error_code = g_ffi->parse(input, &value);
    
    if (error_code != GBLN_OK) {
        const char* error_msg = g_ffi->get_error_message(error_code);
        Tcl_SetResult(interp, (char*)error_msg, TCL_VOLATILE);
        return TCL_ERROR;
    }
    
    Tcl_Obj* result_obj;
    if (Gbln_ValueToTclObj(interp, value, &result_obj) != TCL_OK) {
        g_ffi->free_value(value);
        return TCL_ERROR;
    }
    
    g_ffi->free_value(value);
    Tcl_SetObjResult(interp, result_obj);
    return TCL_OK;
}

/*
 * ::gbln::parse_file - Parse GBLN file
 * 
 * Usage: ::gbln::parse_file $file_path
 * Returns: Tcl dict/list representing the parsed value
 */
int Gbln_ParseFileCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]) {
    if (objc != 2) {
        Tcl_WrongNumArgs(interp, 1, objv, "file_path");
        return TCL_ERROR;
    }
    
    const char* file_path = Tcl_GetString(objv[1]);
    
    GblnValue value;
    int error_code = g_ffi->parse_file(file_path, &value);
    
    if (error_code != GBLN_OK) {
        const char* error_msg = g_ffi->get_error_message(error_code);
        Tcl_SetResult(interp, (char*)error_msg, TCL_VOLATILE);
        return TCL_ERROR;
    }
    
    Tcl_Obj* result_obj;
    if (Gbln_ValueToTclObj(interp, value, &result_obj) != TCL_OK) {
        g_ffi->free_value(value);
        return TCL_ERROR;
    }
    
    g_ffi->free_value(value);
    Tcl_SetObjResult(interp, result_obj);
    return TCL_OK;
}

/*
 * ::gbln::to_string - Serialise to GBLN string (compact)
 * 
 * Usage: ::gbln::to_string $value
 * Returns: GBLN string representation
 */
int Gbln_ToStringCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]) {
    if (objc != 2) {
        Tcl_WrongNumArgs(interp, 1, objv, "value");
        return TCL_ERROR;
    }
    
    GblnValue value;
    if (Gbln_TclObjToValue(interp, objv[1], &value) != TCL_OK) {
        return TCL_ERROR;
    }
    
    char* output;
    int error_code = g_ffi->to_string(value, &output);
    
    if (error_code != GBLN_OK) {
        g_ffi->free_value(value);
        const char* error_msg = g_ffi->get_error_message(error_code);
        Tcl_SetResult(interp, (char*)error_msg, TCL_VOLATILE);
        return TCL_ERROR;
    }
    
    Tcl_SetResult(interp, output, TCL_VOLATILE);
    
    g_ffi->free_string(output);
    g_ffi->free_value(value);
    
    return TCL_OK;
}

/*
 * ::gbln::to_string_pretty - Serialise to GBLN string (formatted)
 * 
 * Usage: ::gbln::to_string_pretty $value
 * Returns: Formatted GBLN string representation
 */
int Gbln_ToStringPrettyCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]) {
    if (objc != 2) {
        Tcl_WrongNumArgs(interp, 1, objv, "value");
        return TCL_ERROR;
    }
    
    GblnValue value;
    if (Gbln_TclObjToValue(interp, objv[1], &value) != TCL_OK) {
        return TCL_ERROR;
    }
    
    char* output;
    int error_code = g_ffi->to_string_pretty(value, &output);
    
    if (error_code != GBLN_OK) {
        g_ffi->free_value(value);
        const char* error_msg = g_ffi->get_error_message(error_code);
        Tcl_SetResult(interp, (char*)error_msg, TCL_VOLATILE);
        return TCL_ERROR;
    }
    
    Tcl_SetResult(interp, output, TCL_VOLATILE);
    
    g_ffi->free_string(output);
    g_ffi->free_value(value);
    
    return TCL_OK;
}

/*
 * ::gbln::write_io - Write GBLN value to file with optional compression
 * 
 * Usage: ::gbln::write_io $value $file_path ?-compression 1?
 * Returns: Empty string on success
 */
int Gbln_WriteIoCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]) {
    if (objc < 3 || objc > 5) {
        Tcl_WrongNumArgs(interp, 1, objv, "value file_path ?-compression 0|1?");
        return TCL_ERROR;
    }
    
    /* Parse arguments */
    Tcl_Obj* value_obj = objv[1];
    const char* file_path = Tcl_GetString(objv[2]);
    int compression = 0;
    
    /* Parse optional -compression flag */
    if (objc >= 4) {
        const char* flag = Tcl_GetString(objv[3]);
        if (strcmp(flag, "-compression") != 0) {
            Tcl_SetResult(interp, "Invalid option. Use: -compression 0|1", TCL_STATIC);
            return TCL_ERROR;
        }
        
        if (objc == 5) {
            if (Tcl_GetIntFromObj(interp, objv[4], &compression) != TCL_OK) {
                return TCL_ERROR;
            }
        } else {
            Tcl_SetResult(interp, "Missing value for -compression", TCL_STATIC);
            return TCL_ERROR;
        }
    }
    
    /* Convert Tcl object to GBLN value */
    GblnValue value;
    if (Gbln_TclObjToValue(interp, value_obj, &value) != TCL_OK) {
        return TCL_ERROR;
    }
    
    /* Create config */
    GblnConfig config = g_ffi->config_new();
    if (config == NULL) {
        g_ffi->free_value(value);
        Tcl_SetResult(interp, "Failed to create config", TCL_STATIC);
        return TCL_ERROR;
    }
    
    g_ffi->config_set_compression(config, compression);
    
    /* Write to file */
    int error_code = g_ffi->write_io(value, file_path, config);
    
    g_ffi->config_free(config);
    g_ffi->free_value(value);
    
    if (error_code != GBLN_OK) {
        const char* error_msg = g_ffi->get_error_message(error_code);
        Tcl_SetResult(interp, (char*)error_msg, TCL_VOLATILE);
        return TCL_ERROR;
    }
    
    return TCL_OK;
}

/*
 * ::gbln::read_io - Read GBLN value from file with optional decompression
 * 
 * Usage: ::gbln::read_io $file_path ?-compression 1?
 * Returns: Tcl dict/list representing the value
 */
int Gbln_ReadIoCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]) {
    if (objc < 2 || objc > 4) {
        Tcl_WrongNumArgs(interp, 1, objv, "file_path ?-compression 0|1?");
        return TCL_ERROR;
    }
    
    /* Parse arguments */
    const char* file_path = Tcl_GetString(objv[1]);
    int compression = 0;
    
    /* Parse optional -compression flag */
    if (objc >= 3) {
        const char* flag = Tcl_GetString(objv[2]);
        if (strcmp(flag, "-compression") != 0) {
            Tcl_SetResult(interp, "Invalid option. Use: -compression 0|1", TCL_STATIC);
            return TCL_ERROR;
        }
        
        if (objc == 4) {
            if (Tcl_GetIntFromObj(interp, objv[3], &compression) != TCL_OK) {
                return TCL_ERROR;
            }
        } else {
            Tcl_SetResult(interp, "Missing value for -compression", TCL_STATIC);
            return TCL_ERROR;
        }
    }
    
    /* Create config */
    GblnConfig config = g_ffi->config_new();
    if (config == NULL) {
        Tcl_SetResult(interp, "Failed to create config", TCL_STATIC);
        return TCL_ERROR;
    }
    
    g_ffi->config_set_compression(config, compression);
    
    /* Read from file */
    GblnValue value;
    int error_code = g_ffi->read_io(file_path, &value, config);
    
    g_ffi->config_free(config);
    
    if (error_code != GBLN_OK) {
        const char* error_msg = g_ffi->get_error_message(error_code);
        Tcl_SetResult(interp, (char*)error_msg, TCL_VOLATILE);
        return TCL_ERROR;
    }
    
    /* Convert to Tcl object */
    Tcl_Obj* result_obj;
    if (Gbln_ValueToTclObj(interp, value, &result_obj) != TCL_OK) {
        g_ffi->free_value(value);
        return TCL_ERROR;
    }
    
    g_ffi->free_value(value);
    Tcl_SetObjResult(interp, result_obj);
    return TCL_OK;
}

/*
 * ::gbln::config - Create and manage GBLN config objects
 * 
 * Usage: 
 *   set cfg [::gbln::config create]
 *   ::gbln::config set_compression $cfg 1
 *   ::gbln::config get_compression $cfg
 *   ::gbln::config free $cfg
 */
int Gbln_ConfigCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]) {
    if (objc < 2) {
        Tcl_WrongNumArgs(interp, 1, objv, "subcommand ?args?");
        return TCL_ERROR;
    }
    
    const char* subcommand = Tcl_GetString(objv[1]);
    
    if (strcmp(subcommand, "create") == 0) {
        if (objc != 2) {
            Tcl_WrongNumArgs(interp, 2, objv, "");
            return TCL_ERROR;
        }
        
        GblnConfig config = g_ffi->config_new();
        if (config == NULL) {
            Tcl_SetResult(interp, "Failed to create config", TCL_STATIC);
            return TCL_ERROR;
        }
        
        /* Return pointer as string (hex) */
        char ptr_str[32];
        snprintf(ptr_str, sizeof(ptr_str), "%p", config);
        Tcl_SetResult(interp, ptr_str, TCL_VOLATILE);
        return TCL_OK;
    }
    
    if (strcmp(subcommand, "set_compression") == 0) {
        if (objc != 4) {
            Tcl_WrongNumArgs(interp, 2, objv, "config_ptr enabled");
            return TCL_ERROR;
        }
        
        GblnConfig config;
        if (sscanf(Tcl_GetString(objv[2]), "%p", &config) != 1) {
            Tcl_SetResult(interp, "Invalid config pointer", TCL_STATIC);
            return TCL_ERROR;
        }
        
        int enabled;
        if (Tcl_GetIntFromObj(interp, objv[3], &enabled) != TCL_OK) {
            return TCL_ERROR;
        }
        
        g_ffi->config_set_compression(config, enabled);
        return TCL_OK;
    }
    
    if (strcmp(subcommand, "get_compression") == 0) {
        if (objc != 3) {
            Tcl_WrongNumArgs(interp, 2, objv, "config_ptr");
            return TCL_ERROR;
        }
        
        GblnConfig config;
        if (sscanf(Tcl_GetString(objv[2]), "%p", &config) != 1) {
            Tcl_SetResult(interp, "Invalid config pointer", TCL_STATIC);
            return TCL_ERROR;
        }
        
        int enabled = g_ffi->config_get_compression(config);
        Tcl_SetObjResult(interp, Tcl_NewIntObj(enabled));
        return TCL_OK;
    }
    
    if (strcmp(subcommand, "free") == 0) {
        if (objc != 3) {
            Tcl_WrongNumArgs(interp, 2, objv, "config_ptr");
            return TCL_ERROR;
        }
        
        GblnConfig config;
        if (sscanf(Tcl_GetString(objv[2]), "%p", &config) != 1) {
            Tcl_SetResult(interp, "Invalid config pointer", TCL_STATIC);
            return TCL_ERROR;
        }
        
        g_ffi->config_free(config);
        return TCL_OK;
    }
    
    Tcl_SetResult(interp, "Invalid subcommand. Use: create, set_compression, get_compression, or free", TCL_STATIC);
    return TCL_ERROR;
}
