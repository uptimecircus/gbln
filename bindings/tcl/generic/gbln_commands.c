/*
 * GBLN Tcl Extension - Command Implementations
 *
 * Copyright 2025 Vivian Voss
 * SPDX-License-Identifier: Apache-2.0
 *
 * ::gbln::parse, parse_file, to_string, to_string_pretty, write_io,
 * read_io and config, on top of the C FFI (core/ffi/include/gbln.h).
 */

#include "gbln.h"
#include <stdio.h>
#include <string.h>

/* Hand a parsed or read value to Tcl as the result and free it */
static int Gbln_ReturnValue(Tcl_Interp* interp, struct GblnValue* value) {
    Tcl_Obj* result;
    int status = Gbln_ValueToTclObj(interp, value, &result);
    gbln_value_free(value);
    if (status == TCL_OK) {
        Tcl_SetObjResult(interp, result);
    }
    return status;
}

int Gbln_ParseCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]) {
    (void)clientData;
    if (objc != 2) {
        Tcl_WrongNumArgs(interp, 1, objv, "gbln_string");
        return TCL_ERROR;
    }
    struct GblnValue* value = NULL;
    if (gbln_parse(Tcl_GetString(objv[1]), &value) != Ok) {
        return Gbln_SetLastError(interp, "GBLN parse failed");
    }
    return Gbln_ReturnValue(interp, value);
}

/* A source file or an I/O file, plain or xz-compressed */
int Gbln_ParseFileCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]) {
    (void)clientData;
    if (objc != 2) {
        Tcl_WrongNumArgs(interp, 1, objv, "file_path");
        return TCL_ERROR;
    }
    struct GblnValue* value = NULL;
    if (gbln_read_io(Tcl_GetString(objv[1]), &value) != Ok) {
        return Gbln_SetLastError(interp, "GBLN file could not be read");
    }
    return Gbln_ReturnValue(interp, value);
}

/* Convert a Tcl value and write it with the given writer */
static int Gbln_WriteString(Tcl_Interp* interp, Tcl_Obj* obj, char* (*writer)(const struct GblnValue*)) {
    struct GblnValue* value;
    if (Gbln_TclObjToValue(interp, obj, &value) != TCL_OK) {
        return TCL_ERROR;
    }
    char* text = writer(value);
    gbln_value_free(value);
    if (text == NULL) {
        return Gbln_SetLastError(interp, "GBLN value could not be written");
    }
    Tcl_SetObjResult(interp, Tcl_NewStringObj(text, -1));
    gbln_string_free(text);
    return TCL_OK;
}

int Gbln_ToStringCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]) {
    (void)clientData;
    if (objc != 2) {
        Tcl_WrongNumArgs(interp, 1, objv, "value");
        return TCL_ERROR;
    }
    return Gbln_WriteString(interp, objv[1], gbln_to_string);
}

int Gbln_ToStringPrettyCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]) {
    (void)clientData;
    if (objc != 2) {
        Tcl_WrongNumArgs(interp, 1, objv, "value");
        return TCL_ERROR;
    }
    return Gbln_WriteString(interp, objv[1], gbln_to_string_pretty);
}

/* Read the optional "-compression 0|1" pair starting at objv[at] */
static int Gbln_CompressionOption(Tcl_Interp* interp, int objc, Tcl_Obj* const objv[], int at, int* compression) {
    *compression = 0;
    if (objc == at) {
        return TCL_OK;
    }
    if (objc != at + 2 || strcmp(Tcl_GetString(objv[at]), "-compression") != 0) {
        Tcl_SetObjResult(interp, Tcl_NewStringObj("Invalid option. Use: -compression 0|1", -1));
        return TCL_ERROR;
    }
    return Tcl_GetBooleanFromObj(interp, objv[at + 1], compression);
}

/* ::gbln::write_io value file_path ?-compression 0|1? (MINI GBLN) */
int Gbln_WriteIoCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]) {
    (void)clientData;
    int compression;
    if (objc < 3) {
        Tcl_WrongNumArgs(interp, 1, objv, "value file_path ?-compression 0|1?");
        return TCL_ERROR;
    }
    if (Gbln_CompressionOption(interp, objc, objv, 3, &compression) != TCL_OK) {
        return TCL_ERROR;
    }

    struct GblnValue* value;
    if (Gbln_TclObjToValue(interp, objv[1], &value) != TCL_OK) {
        return TCL_ERROR;
    }
    struct GblnConfig* config = gbln_config_new(true, compression != 0, 6, 2, true);
    enum GblnErrorCode code = gbln_write_io(value, Tcl_GetString(objv[2]), config);
    gbln_config_free(config);
    gbln_value_free(value);
    return code == Ok ? TCL_OK : Gbln_SetLastError(interp, "GBLN file could not be written");
}

/* ::gbln::read_io file_path ?-compression 0|1?: compression is detected,
 * the option is accepted for symmetry with write_io */
int Gbln_ReadIoCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]) {
    (void)clientData;
    int compression;
    if (objc < 2) {
        Tcl_WrongNumArgs(interp, 1, objv, "file_path ?-compression 0|1?");
        return TCL_ERROR;
    }
    if (Gbln_CompressionOption(interp, objc, objv, 2, &compression) != TCL_OK) {
        return TCL_ERROR;
    }
    struct GblnValue* value = NULL;
    if (gbln_read_io(Tcl_GetString(objv[1]), &value) != Ok) {
        return Gbln_SetLastError(interp, "GBLN file could not be read");
    }
    return Gbln_ReturnValue(interp, value);
}

/* A config handle travels through Tcl as the text of its pointer */
static int Gbln_ConfigFromObj(Tcl_Interp* interp, Tcl_Obj* obj, struct GblnConfig** config) {
    void* pointer = NULL;
    if (sscanf(Tcl_GetString(obj), "%p", &pointer) != 1 || pointer == NULL) {
        Tcl_SetObjResult(interp, Tcl_NewStringObj("Invalid config handle", -1));
        return TCL_ERROR;
    }
    *config = (struct GblnConfig*)pointer;
    return TCL_OK;
}

/*
 * ::gbln::config create
 * ::gbln::config set_compression handle 0|1
 * ::gbln::config get_compression handle
 * ::gbln::config free handle
 */
int Gbln_ConfigCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]) {
    (void)clientData;
    struct GblnConfig* config;
    if (objc < 2) {
        Tcl_WrongNumArgs(interp, 1, objv, "create|set_compression|get_compression|free ?args?");
        return TCL_ERROR;
    }
    const char* sub = Tcl_GetString(objv[1]);

    if (strcmp(sub, "create") == 0 && objc == 2) {
        char handle[32];
        snprintf(handle, sizeof(handle), "%p", (void*)gbln_config_new_io());
        Tcl_SetObjResult(interp, Tcl_NewStringObj(handle, -1));
        return TCL_OK;
    }
    if (objc < 3 || Gbln_ConfigFromObj(interp, objv[2], &config) != TCL_OK) {
        if (objc < 3) {
            Tcl_WrongNumArgs(interp, 2, objv, "handle ?value?");
        }
        return TCL_ERROR;
    }
    if (strcmp(sub, "set_compression") == 0 && objc == 4) {
        int enabled;
        if (Tcl_GetBooleanFromObj(interp, objv[3], &enabled) != TCL_OK) {
            return TCL_ERROR;
        }
        gbln_config_set_compress(config, enabled != 0);
        return TCL_OK;
    }
    if (strcmp(sub, "get_compression") == 0 && objc == 3) {
        Tcl_SetObjResult(interp, Tcl_NewBooleanObj(gbln_config_get_compress(config)));
        return TCL_OK;
    }
    if (strcmp(sub, "free") == 0 && objc == 3) {
        gbln_config_free(config);
        return TCL_OK;
    }
    Tcl_SetObjResult(interp, Tcl_NewStringObj("Use: create, set_compression, get_compression or free", -1));
    return TCL_ERROR;
}
