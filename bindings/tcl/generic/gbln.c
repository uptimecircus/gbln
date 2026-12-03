/*
 * GBLN Tcl Extension - Main Entry Point
 *
 * Copyright 2025 Vivian Voss
 * SPDX-License-Identifier: Apache-2.0
 *
 * Registers the ::gbln commands. libgbln is linked, not loaded by hand.
 */

#include "gbln.h"

/* Commands every interpreter gets, safe ones included */
static int Gbln_RegisterCommon(Tcl_Interp* interp) {
    /* Require the Tcl it was built against: 8.6 or later */
    if (Tcl_InitStubs(interp, TCL_VERSION, 0) == NULL) {
        return TCL_ERROR;
    }
    Tcl_CreateObjCommand(interp, "::gbln::parse", Gbln_ParseCmd, NULL, NULL);
    Tcl_CreateObjCommand(interp, "::gbln::to_string", Gbln_ToStringCmd, NULL, NULL);
    Tcl_CreateObjCommand(interp, "::gbln::to_string_pretty", Gbln_ToStringPrettyCmd, NULL, NULL);
    Tcl_CreateObjCommand(interp, "::gbln::config", Gbln_ConfigCmd, NULL, NULL);
    return TCL_OK;
}

/* File I/O commands: not for safe interpreters */
static void Gbln_RegisterIo(Tcl_Interp* interp) {
    Tcl_CreateObjCommand(interp, "::gbln::parse_file", Gbln_ParseFileCmd, NULL, NULL);
    Tcl_CreateObjCommand(interp, "::gbln::write_io", Gbln_WriteIoCmd, NULL, NULL);
    Tcl_CreateObjCommand(interp, "::gbln::read_io", Gbln_ReadIoCmd, NULL, NULL);
}

int DLLEXPORT Gbln_Init(Tcl_Interp* interp) {
    if (Gbln_RegisterCommon(interp) != TCL_OK) {
        return TCL_ERROR;
    }
    Gbln_RegisterIo(interp);
    return Tcl_PkgProvide(interp, "gbln", "0.10.1");
}

int DLLEXPORT Gbln_SafeInit(Tcl_Interp* interp) {
    if (Gbln_RegisterCommon(interp) != TCL_OK) {
        return TCL_ERROR;
    }
    return Tcl_PkgProvide(interp, "gbln", "0.10.1");
}

int DLLEXPORT Gbln_Unload(Tcl_Interp* interp, int flags) {
    (void)interp;
    (void)flags;
    return TCL_OK;
}
