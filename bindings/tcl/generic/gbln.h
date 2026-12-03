/*
 * GBLN Tcl Extension - Header File
 *
 * Copyright 2025 Vivian Voss
 * SPDX-License-Identifier: Apache-2.0
 *
 * Tcl C extension for GBLN (Goblin Bounded Lean Notation), linked against
 * the C FFI library libgbln. The FFI's own declarations come from its
 * header, core/ffi/include/gbln.h, found through the include path (-I);
 * the compiler checks every call against them.
 */

#ifndef GBLN_TCL_H
#define GBLN_TCL_H

#include <tcl.h>

/* Tcl 9 counts sizes in Tcl_Size (64 bit); Tcl 8.6 in int */
#ifndef TCL_SIZE_MAX
typedef int Tcl_Size;
#endif

/* The C FFI header (same file name, other directory: angle brackets) */
#include <gbln.h>

/*
 * Value conversion (gbln_conversion.c)
 */
int Gbln_ValueToTclObj(Tcl_Interp* interp, const struct GblnValue* value, Tcl_Obj** out_obj);
int Gbln_TclObjToValue(Tcl_Interp* interp, Tcl_Obj* obj, struct GblnValue** out_value);
int Gbln_SetLastError(Tcl_Interp* interp, const char* fallback);

/*
 * Command implementations (gbln_commands.c)
 */
int Gbln_ParseCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]);
int Gbln_ParseFileCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]);
int Gbln_ToStringCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]);
int Gbln_ToStringPrettyCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]);
int Gbln_WriteIoCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]);
int Gbln_ReadIoCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]);
int Gbln_ConfigCmd(ClientData clientData, Tcl_Interp* interp, int objc, Tcl_Obj* const objv[]);

#endif /* GBLN_TCL_H */
