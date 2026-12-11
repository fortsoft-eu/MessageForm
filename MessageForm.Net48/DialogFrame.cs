/**
 * This is open-source software licensed under the terms of the MIT License.
 *
 * Copyright (c) 2020-2023 Petr Červinka - FortSoft <cervinka@fortsoft.eu>
 *
 * Permission is hereby granted, free of charge, to any person obtaining a copy
 * of this software and associated documentation files (the "Software"), to deal
 * in the Software without restriction, including without limitation the rights
 * to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
 * copies of the Software, and to permit persons to whom the Software is
 * furnished to do so, subject to the following conditions:
 *
 * The above copyright notice and this permission notice shall be included in all
 * copies or substantial portions of the Software.
 *
 * THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
 * IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
 * FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
 * AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
 * LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
 * OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
 * SOFTWARE.
 **
 * Last modified for version 2.0.0.0
 */

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace MessageForm {

    /// <summary>
    /// Applies a local classic frame and palette to the sample message dialog.
    /// </summary>
    internal sealed class DialogFrame : NativeWindow {

        /// <summary>
        /// Selects the system theme or the local appearance applied to the sample dialog.
        /// </summary>
        internal enum Mode {

            /// <summary>
            /// Uses the normal dialog appearance supplied by Windows.
            /// </summary>
            System,

            /// <summary>
            /// Uses basic Windows rendering without the local classic frame.
            /// </summary>
            WindowsBasic,

            /// <summary>
            /// Uses the local Windows Standard frame, colors, and caption font.
            /// </summary>
            WindowsStandard,

            /// <summary>
            /// Uses the local Windows Classic frame, colors, and caption font.
            /// </summary>
            WindowsClassic
        }

        /// <summary>
        /// Represents a Win32 rectangle with signed edge coordinates.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRectangle {

            /// <summary>
            /// Stores the four edges of the native rectangle.
            /// </summary>
            internal int Left, Top, Right, Bottom;
        }

        /// <summary>
        /// Stores the position and 16-bit color channels used by GDI gradient filling.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct GradientVertex {

            /// <summary>
            /// Stores the gradient vertex position in device coordinates.
            /// </summary>
            internal int X, Y;

            /// <summary>
            /// Stores the 16-bit color channels supplied to GradientFill.
            /// </summary>
            internal ushort Red, Green, Blue, Alpha;

            /// <summary>
            /// Initializes a GDI gradient vertex from its position and managed color.
            /// </summary>
            internal GradientVertex(int x, int y, Color color) {
                X = x;
                Y = y;
                Red = (ushort)(color.R << 8);
                Green = (ushort)(color.G << 8);
                Blue = (ushort)(color.B << 8);
                Alpha = 0;
            }
        }

        /// <summary>
        /// Identifies the two vertices that bound a rectangular gradient.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct GradientRectangle {

            /// <summary>
            /// Stores the indexes of the gradient rectangle&apos;s opposite vertices.
            /// </summary>
            internal uint UpperLeft, LowerRight;
        }

        /// <summary>
        /// Matches the Win32 PAINTSTRUCT layout used by BeginPaint and EndPaint.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct PaintData {

            /// <summary>
            /// Stores the device context supplied for the native paint operation.
            /// </summary>
            internal IntPtr Context;

            /// <summary>
            /// Indicates whether the background must be erased during painting.
            /// </summary>
            internal int Erase;

            /// <summary>
            /// Stores the rectangle supplied for the native paint or owner-draw operation.
            /// </summary>
            internal NativeRectangle Bounds;

            /// <summary>
            /// Preserves the native painting state fields in the PAINTSTRUCT layout.
            /// </summary>
            internal int Restore, Incremental;

            /// <summary>
            /// Reserves the byte storage required by the native PAINTSTRUCT layout.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            internal byte[] Reserved;
        }

        /// <summary>
        /// Matches the Win32 DRAWITEMSTRUCT layout supplied to owner-drawn controls.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct DrawItem {

            /// <summary>
            /// Identifies the owner-drawn item, requested operation, and drawing state.
            /// </summary>
            internal int Type, ControlId, ItemId, Action, State;

            /// <summary>
            /// Stores the target window and device context for owner drawing.
            /// </summary>
            internal IntPtr Window, Context;

            /// <summary>
            /// Stores the rectangle supplied for the native paint or owner-draw operation.
            /// </summary>
            internal NativeRectangle Bounds;

            /// <summary>
            /// Stores the application-defined data associated with the owner-drawn item.
            /// </summary>
            internal UIntPtr Data;
        }

        /// <summary>
        /// Matches the native CREATESTRUCT layout received when a window is created.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct NativeCreation {

            /// <summary>
            /// Stores the creation parameter, module, menu, and parent handles.
            /// </summary>
            internal IntPtr Parameters, Instance, Menu, Parent;

            /// <summary>
            /// Stores the initial window dimensions, position, and style bits.
            /// </summary>
            internal int Height, Width, Y, X, Style;

            /// <summary>
            /// Stores the native window-name and window-class pointers.
            /// </summary>
            internal IntPtr Name, Class;

            /// <summary>
            /// Stores the extended style bits in the native window-creation structure.
            /// </summary>
            internal int ExtendedStyle;
        }

        /// <summary>
        /// Matches the Unicode LOGFONT layout used to inspect and create GDI fonts.
        /// </summary>
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private sealed class FontDescription {

            /// <summary>
            /// Stores the font dimensions, text angles, and requested weight.
            /// </summary>
            internal int Height, Width, Escapement, Orientation, Weight;

            /// <summary>
            /// Stores the font decoration, character set, precision, and rasterization options.
            /// </summary>
            internal byte Italic, Underline, StrikeOut, CharacterSet, OutPrecision, ClipPrecision, Quality;

            /// <summary>
            /// Stores the native font pitch and family classification.
            /// </summary>
            internal byte PitchAndFamily;

            /// <summary>
            /// Stores the null-terminated native font face name.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            internal string Family;
        }

        /// <summary>
        /// Receives the sample dialog handle when the window is ready for image capture.
        /// </summary>
        private delegate void WindowCapture(IntPtr window);

        /// <summary>
        /// Creates a configured dialog on the thread that will display or capture it.
        /// </summary>
        /// <returns>A new dialog that the caller owns and disposes.</returns>
        internal delegate Form FormFactory();

        /// <summary>
        /// Captures a dialog using the calling thread and its current desktop.
        /// </summary>
        /// <returns>The captured bitmap that the caller owns and disposes.</returns>
        private delegate Bitmap ImageRenderer();

        /// <summary>
        /// Receives CBT notifications for window creation, activation, and keyboard focus.
        /// </summary>
        private delegate IntPtr CbtHook(int code, IntPtr window, IntPtr data);

        /// <summary>
        /// Identifies the CBT hook and the creation, activation, and focus notifications it handles.
        /// </summary>
        private const int WH_CBT = 5, HCBT_CREATEWND = 3, HCBT_ACTIVATE = 5, HCBT_SETFOCUS = 9;

        /// <summary>
        /// Selects child-window traversal and the extended style that prevents activation.
        /// </summary>
        private const int GW_CHILD = 5, GW_HWNDNEXT = 2, WS_EX_NOACTIVATE = 0x08000000;

        /// <summary>
        /// Selects the normal and extended window-style fields.
        /// </summary>
        private const int GWL_STYLE = -16, GWL_EXSTYLE = -20;

        /// <summary>
        /// Identifies the system-menu and context-help window styles.
        /// </summary>
        private const int WS_SYSMENU = 0x00080000, WS_EX_CONTEXTHELP = 0x00000400;

        /// <summary>
        /// Identifies child-window clipping and the native paint message.
        /// </summary>
        private const int WS_CLIPCHILDREN = 0x02000000, WM_PAINT = 0x000F;

        /// <summary>
        /// Identifies disabled menu-command states and inactive frame-control rendering.
        /// </summary>
        private const int DisabledMenu = 0x0003, DFCS_INACTIVE = 0x0100;

        /// <summary>
        /// Identifies background erasing, owner drawing, and pending window-style changes.
        /// </summary>
        private const int WM_ERASEBKGND = 0x0014, WM_DRAWITEM = 0x002B, WM_STYLECHANGING = 0x007C;

        /// <summary>
        /// Identifies native font access and final window-handle destruction.
        /// </summary>
        private const int WM_SETFONT = 0x0030, WM_GETFONT = 0x0031, WM_NCDESTROY = 0x0082;

        /// <summary>
        /// Identifies dialog-key handling and native button-style changes.
        /// </summary>
        private const int WM_GETDLGCODE = 0x0087, BM_SETSTYLE = 0x00F4;

        /// <summary>
        /// Selects the button-type bits and owner-drawn button rendering.
        /// </summary>
        private const int BS_TYPEMASK = 0x000F, BS_OWNERDRAW = 0x000B;

        /// <summary>
        /// Identifies ordinary and default push-button styles.
        /// </summary>
        private const int BS_PUSHBUTTON = 0, BS_DEFPUSHBUTTON = 1;

        /// <summary>
        /// Identifies the default-button state returned to the dialog manager.
        /// </summary>
        private const int DLGC_DEFPUSHBUTTON = 0x0010, DLGC_UNDEFPUSHBUTTON = 0x0020;

        /// <summary>
        /// Identifies owner-drawn buttons and their pressed or disabled states.
        /// </summary>
        private const int ODT_BUTTON = 4, ODS_SELECTED = 0x0001, ODS_DISABLED = 0x0004;

        /// <summary>
        /// Identifies focus and the visibility of keyboard cues in owner drawing.
        /// </summary>
        private const int ODS_FOCUS = 0x0010, ODS_NOACCEL = 0x0100, ODS_NOFOCUSRECT = 0x0200;

        /// <summary>
        /// Selects push-button drawing through DrawFrameControl.
        /// </summary>
        private const int DFC_BUTTON = 4, DFCS_BUTTONPUSH = 0x0010;

        /// <summary>
        /// Selects button-text alignment, ellipsis, and mnemonic processing.
        /// </summary>
        private const int DrawButtonText = 0x8025, DT_HIDEPREFIX = 0x00100000;

        /// <summary>
        /// Identifies requests for dialog and static-control colors.
        /// </summary>
        private const int WM_CTLCOLORDLG = 0x0136, WM_CTLCOLORSTATIC = 0x0138;

        /// <summary>
        /// Selects caption-text drawing and transparent text backgrounds.
        /// </summary>
        private const int DrawCaptionText = 0x8824, TRANSPARENT = 1;

        /// <summary>
        /// Selects the native font quality and default character set.
        /// </summary>
        private const byte NONANTIALIASED_QUALITY = 3, DEFAULT_CHARSET = 1;

        /// <summary>
        /// Defines the classic font point size, point-to-pixel conversion, and native font weights.
        /// </summary>
        private const int NativeFontSize = 8, PointsPerInch = 72, FW_NORMAL = 400, FW_BOLD = 700;

        /// <summary>
        /// Identifies canceled mouse interaction and window-text changes.
        /// </summary>
        private const int WM_CANCELMODE = 0x001F, WM_SETTEXT = 0x000C;

        /// <summary>
        /// Identifies nonclient layout and hit-testing messages.
        /// </summary>
        private const int WM_NCCALCSIZE = 0x0083, WM_NCHITTEST = 0x0084;

        /// <summary>
        /// Identifies nonclient repainting and frame activation.
        /// </summary>
        private const int WM_NCPAINT = 0x0085, WM_NCACTIVATE = 0x0086;

        /// <summary>
        /// Identifies caption-area mouse presses and double-clicks.
        /// </summary>
        private const int WM_NCLBUTTONDOWN = 0x00A1, WM_NCLBUTTONDBLCLK = 0x00A3;

        /// <summary>
        /// Identifies the native themed-caption and themed-frame drawing messages.
        /// </summary>
        private const int WM_NCUAHDRAWCAPTION = 0x00AE, WM_NCUAHDRAWFRAME = 0x00AF;

        /// <summary>
        /// Identifies mouse movement into and out of the nonclient area.
        /// </summary>
        private const int WM_NCMOUSEMOVE = 0x00A0, WM_NCMOUSELEAVE = 0x02A2;

        /// <summary>
        /// Identifies system commands and client-area mouse interaction.
        /// </summary>
        private const int WM_SYSCOMMAND = 0x0112, WM_MOUSEMOVE = 0x0200, WM_LBUTTONUP = 0x0202;

        /// <summary>
        /// Identifies lost mouse capture and requests to render the window to a device context.
        /// </summary>
        private const int WM_CAPTURECHANGED = 0x0215, WM_PRINT = 0x0317;

        /// <summary>
        /// Identifies the border, caption buttons, and draggable caption in native hit tests.
        /// </summary>
        private const int HTBORDER = 18, HTCLOSE = 20, HTHELP = 21, HTCAPTION = 2;

        /// <summary>
        /// Selects the standard close and context-help system commands.
        /// </summary>
        private const int SC_CLOSE = 0xF060, SC_CONTEXTHELP = 0xF180;

        /// <summary>
        /// Selects frame, client-area, and child-window rendering for WM_PRINT.
        /// </summary>
        private const int PRF_NONCLIENT = 0x0002, PrintWindowRegions = 0x001E;

        /// <summary>
        /// Selects the standard native OK result.
        /// </summary>
        private const int IDOK = 1;

        /// <summary>
        /// Defines the desktop access required to create and capture the isolated preview.
        /// </summary>
        private const int CaptureDesktopAccess = 0x008B;

        /// <summary>
        /// Selects the DWM policy used to disable native nonclient rendering.
        /// </summary>
        private const int DWMWA_NCRENDERING_POLICY = 2, DWMNCRP_DISABLED = 1;

        /// <summary>
        /// Selects the visible DWM frame bounds without invisible resize borders.
        /// </summary>
        private const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;

        /// <summary>
        /// Selects frame updates and display without resizing, moving, reordering, or activating the window.
        /// </summary>
        private const int SWP_NOSIZE = 0x0001, SWP_NOMOVE = 0x0002, SWP_NOZORDER = 0x0004,
            SWP_NOACTIVATE = 0x0010, SWP_FRAMECHANGED = 0x0020, SWP_SHOWWINDOW = 0x0040;

        /// <summary>
        /// Requests complete composited capture and synchronous repainting of the frame and child windows.
        /// </summary>
        private const int PW_RENDERFULLCONTENT = 0x0002, RedrawCapture = 0x0585;

        /// <summary>
        /// Requests invalidation of the nonclient frame.
        /// </summary>
        private const int RedrawNonClient = 0x0401;

        /// <summary>
        /// Selects close and help caption-button rendering, including the pressed state.
        /// </summary>
        private const int DFC_CAPTION = 1, DFCS_CAPTIONCLOSE = 0, DFCS_CAPTIONHELP = 4, DFCS_PUSHED = 0x0200;

        /// <summary>
        /// Defines the classic caption height and the reference DPI used for scaling.
        /// </summary>
        private const int ClassicCaptionHeight = 18, DefaultDpi = 96;

        /// <summary>
        /// Selects horizontal GDI gradient filling.
        /// </summary>
        private const uint GRADIENT_FILL_RECT_H = 0;

        /// <summary>
        /// References the managed dialog whose local frame is being customized.
        /// </summary>
        private readonly Form form;

        /// <summary>
        /// Stores the font family selected for the local classic appearance.
        /// </summary>
        private readonly string classicFamily;

        /// <summary>
        /// Stores the DPI-scaled GDI font height for native controls.
        /// </summary>
        private readonly int nativeFontHeight;

        /// <summary>
        /// Owns the native control hooks used by the local dialog appearance.
        /// </summary>
        private readonly List<PaletteControl> controls = new List<PaletteControl>();

        /// <summary>
        /// Owns the GDI brush and font used to draw the local frame.
        /// </summary>
        private IntPtr faceBrush, captionFont;

        /// <summary>
        /// Stores the appearance selected for this dialog instance.
        /// </summary>
        private readonly Mode mode;

        /// <summary>
        /// Stores the control face and active or inactive caption-gradient colors.
        /// </summary>
        private readonly Color face, activeStart, activeEnd, inactiveEnd;

        /// <summary>
        /// Stores the image color substitutions used by the selected appearance.
        /// </summary>
        private readonly ColorMap[] palette;

        /// <summary>
        /// Stores the measured frame, inset, and caption-button dimensions.
        /// </summary>
        private readonly Size border, edge, captionButton;

        /// <summary>
        /// Stores the scaled caption height and caption separator thickness.
        /// </summary>
        private readonly int captionHeight, separator;

        /// <summary>
        /// Identifies the caption button currently pressed by the mouse.
        /// </summary>
        private int pressed;

        /// <summary>
        /// Tracks caption-button mouse capture and the frame&apos;s activation state.
        /// </summary>
        private bool held, active;

        /// <summary>
        /// Overrides the theme association of the specified native control.
        /// </summary>
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int SetWindowTheme(IntPtr window, string application, string classes);

        /// <summary>
        /// Sets a Desktop Window Manager attribute for the dialog window.
        /// </summary>
        [DllImport("dwmapi.dll", ExactSpelling = true)]
        private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value,
            int size);

        /// <summary>
        /// Waits for the calling application's pending DWM updates before capturing its window.
        /// </summary>
        /// <returns>The HRESULT status of the synchronization request.</returns>
        [DllImport("dwmapi.dll", ExactSpelling = true)]
        private static extern int DwmFlush();

        /// <summary>
        /// Reads a rectangle-valued Desktop Window Manager attribute for the specified window.
        /// </summary>
        /// <param name="window">The native window whose attribute is requested.</param>
        /// <param name="attribute">The DWM attribute identifier.</param>
        /// <param name="value">Receives the rectangle stored in the requested attribute.</param>
        /// <param name="size">The size of the output rectangle in bytes.</param>
        /// <returns>The HRESULT status of the attribute query.</returns>
        [DllImport("dwmapi.dll", ExactSpelling = true)]
        private static extern int DwmGetWindowAttribute(IntPtr window, int attribute,
            out NativeRectangle value, int size);

        /// <summary>
        /// Converts physical screen coordinates using the legacy window-coordinate transformation.
        /// </summary>
        /// <param name="window">The window whose coordinate transformation is used.</param>
        /// <param name="point">The physical point to replace with its logical coordinates.</param>
        /// <returns>True if the coordinate conversion succeeds.</returns>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern bool PhysicalToLogicalPoint(IntPtr window, ref Point point);

        /// <summary>
        /// Converts physical screen coordinates using the target window's DPI awareness.
        /// </summary>
        /// <param name="window">The window whose DPI coordinate transformation is used.</param>
        /// <param name="point">The physical point to replace with its logical coordinates.</param>
        /// <returns>True if the coordinate conversion succeeds.</returns>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern bool PhysicalToLogicalPointForPerMonitorDPI(IntPtr window, ref Point point);

        /// <summary>
        /// Copies the native window and its frame into the supplied device context.
        /// </summary>
        /// <param name="window">The native window to capture.</param>
        /// <param name="context">The destination device context.</param>
        /// <param name="flags">The native capture options.</param>
        /// <returns>True if the window image is copied successfully.</returns>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern bool PrintWindow(IntPtr window, IntPtr context, int flags);

        /// <summary>
        /// Brings the specified window to the foreground and activates it.
        /// </summary>
        /// <param name="window">The native window to activate.</param>
        /// <returns>True if the window is brought to the foreground.</returns>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern bool SetForegroundWindow(IntPtr window);

        /// <summary>
        /// Copies a rectangular pixel region between device contexts using the specified raster operation.
        /// </summary>
        /// <param name="target">The destination device context.</param>
        /// <param name="x">The destination rectangle's left coordinate.</param>
        /// <param name="y">The destination rectangle's top coordinate.</param>
        /// <param name="width">The width of the region to copy.</param>
        /// <param name="height">The height of the region to copy.</param>
        /// <param name="source">The source device context.</param>
        /// <param name="sourceX">The source rectangle's left coordinate.</param>
        /// <param name="sourceY">The source rectangle's top coordinate.</param>
        /// <param name="operation">The raster operation applied to the source and destination pixels.</param>
        /// <returns>True if the pixel region is copied successfully.</returns>
        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool BitBlt(IntPtr target, int x, int y, int width, int height,
            IntPtr source, int sourceX, int sourceY, int operation);

        /// <summary>
        /// Reads the outer window rectangle in screen coordinates.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern bool GetWindowRect(IntPtr window, out NativeRectangle rectangle);

        /// <summary>
        /// Checks whether the native window has the visible style.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern bool IsWindowVisible(IntPtr window);

        /// <summary>
        /// Reads the native window&apos;s client-area dimensions.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern bool GetClientRect(IntPtr window, out NativeRectangle rectangle);

        /// <summary>
        /// Updates native window placement, visibility, or frame calculations.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int x, int y, int width,
            int height, int flags);

        /// <summary>
        /// Acquires a device context that includes the window&apos;s nonclient frame.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern IntPtr GetWindowDC(IntPtr window);

        /// <summary>
        /// Releases a device context obtained for the specified window.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern int ReleaseDC(IntPtr window, IntPtr context);

        /// <summary>
        /// Invalidates or repaints the selected native window regions.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern bool RedrawWindow(IntPtr window, IntPtr rectangle, IntPtr region, int flags);

        /// <summary>
        /// Returns the active window associated with the calling thread.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern IntPtr GetActiveWindow();

        /// <summary>
        /// Routes mouse input to the specified window during caption-button interaction.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern IntPtr SetCapture(IntPtr window);

        /// <summary>
        /// Returns the window currently holding mouse capture.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern IntPtr GetCapture();

        /// <summary>
        /// Releases mouse capture from the current thread.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern bool ReleaseCapture();

        /// <summary>
        /// Queues a native window message without waiting for its handler.
        /// </summary>
        [DllImport("user32.dll", EntryPoint = "PostMessageW", ExactSpelling = true)]
        private static extern bool PostMessage(IntPtr window, int message, IntPtr command, IntPtr point);

        /// <summary>
        /// Draws a standard native caption button or push button.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern bool DrawFrameControl(IntPtr context, ref NativeRectangle rectangle, int type,
            int state);

        /// <summary>
        /// Returns the identifier of the calling Windows thread.
        /// </summary>
        [DllImport("kernel32.dll", ExactSpelling = true)]
        private static extern uint GetCurrentThreadId();

        /// <summary>
        /// Creates the desktop used to prepare an isolated dialog capture.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr CreateDesktopW(string name, IntPtr device, IntPtr mode, int flags,
            int access, IntPtr security);

        /// <summary>
        /// Associates the calling thread with the specified desktop.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool SetThreadDesktop(IntPtr desktop);

        /// <summary>
        /// Closes a desktop handle owned by the capture operation.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool CloseDesktop(IntPtr desktop);

        /// <summary>
        /// Closes a native modal dialog with the supplied result.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool EndDialog(IntPtr window, IntPtr result);

        /// <summary>
        /// Installs the CBT hook used to observe dialog creation and activation.
        /// </summary>
        [DllImport("user32.dll", EntryPoint = "SetWindowsHookExW", ExactSpelling = true, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int type, CbtHook callback, IntPtr module, uint thread);

        /// <summary>
        /// Removes the native CBT hook after the capture operation.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool UnhookWindowsHookEx(IntPtr hook);

        /// <summary>
        /// Forwards a CBT notification to the next registered hook.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr window, IntPtr data);

        /// <summary>
        /// Reads a native window&apos;s registered class name.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
        private static extern int GetClassNameW(IntPtr window, StringBuilder name, int capacity);

        /// <summary>
        /// Reads the selected native window-style field.
        /// </summary>
        [DllImport("user32.dll", EntryPoint = "GetWindowLongW", ExactSpelling = true)]
        private static extern int GetWindowLong(IntPtr window, int index);

        /// <summary>
        /// Updates the selected native window-style field.
        /// </summary>
        [DllImport("user32.dll", EntryPoint = "SetWindowLongW", ExactSpelling = true, SetLastError = true)]
        private static extern int SetWindowLong(IntPtr window, int index, int value);

        /// <summary>
        /// Reads the number of characters in the native window caption.
        /// </summary>
        [DllImport("user32.dll", EntryPoint = "GetWindowTextLengthW", ExactSpelling = true)]
        private static extern int GetWindowTextLength(IntPtr window);

        /// <summary>
        /// Copies the native window caption into a managed character buffer.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
        private static extern int GetWindowTextW(IntPtr window, StringBuilder text, int capacity);

        /// <summary>
        /// Finds a child or sibling window using the requested native relationship.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern IntPtr GetWindow(IntPtr window, int relation);

        /// <summary>
        /// Retrieves the dialog&apos;s native system menu.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern IntPtr GetSystemMenu(IntPtr window, bool reset);

        /// <summary>
        /// Reads the state flags of a native system-menu command.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern int GetMenuState(IntPtr menu, int item, int flags);

        /// <summary>
        /// Converts a client-area point to screen coordinates.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern bool ClientToScreen(IntPtr window, ref Point point);

        /// <summary>
        /// Begins a native paint operation and retrieves its device context and update region.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern IntPtr BeginPaint(IntPtr window, out PaintData paint);

        /// <summary>
        /// Completes a native paint operation and releases its painting resources.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern bool EndPaint(IntPtr window, ref PaintData paint);

        /// <summary>
        /// Fills a native rectangle with the supplied GDI brush.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern int FillRect(IntPtr context, ref NativeRectangle rectangle, IntPtr brush);

        /// <summary>
        /// Fills the caption rectangle using the supplied GDI gradient vertices.
        /// </summary>
        [DllImport("msimg32.dll", ExactSpelling = true)]
        private static extern bool GradientFill(IntPtr context, [In] GradientVertex[] vertices,
            uint vertexCount, ref GradientRectangle rectangle, uint rectangleCount, uint mode);

        /// <summary>
        /// Creates the solid GDI brush used for the dialog face.
        /// </summary>
        [DllImport("gdi32.dll", ExactSpelling = true)]
        private static extern IntPtr CreateSolidBrush(int color);

        /// <summary>
        /// Releases an owned GDI brush or font.
        /// </summary>
        [DllImport("gdi32.dll", ExactSpelling = true)]
        private static extern bool DeleteObject(IntPtr handle);

        /// <summary>
        /// Sets the background color of the selected device context.
        /// </summary>
        [DllImport("gdi32.dll", ExactSpelling = true)]
        private static extern int SetBkColor(IntPtr context, int color);

        /// <summary>
        /// Selects opaque or transparent text backgrounds for the device context.
        /// </summary>
        [DllImport("gdi32.dll", ExactSpelling = true)]
        private static extern int SetBkMode(IntPtr context, int mode);

        /// <summary>
        /// Sets the text color of the selected device context.
        /// </summary>
        [DllImport("gdi32.dll", ExactSpelling = true)]
        private static extern int SetTextColor(IntPtr context, int color);

        /// <summary>
        /// Selects a font or other GDI object into the device context.
        /// </summary>
        [DllImport("gdi32.dll", ExactSpelling = true)]
        private static extern IntPtr SelectObject(IntPtr context, IntPtr value);

        /// <summary>
        /// Creates a GDI font from the supplied Unicode LOGFONT description.
        /// </summary>
        [DllImport("gdi32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr CreateFontIndirectW([In] FontDescription description);

        /// <summary>
        /// Reads the LOGFONT description of an existing native font.
        /// </summary>
        [DllImport("gdi32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
        private static extern int GetObjectW(IntPtr handle, int size, [Out] FontDescription description);

        /// <summary>
        /// Draws caption or button text using the supplied rectangle and formatting flags.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
        private static extern int DrawTextW(IntPtr context, string text, int length,
            ref NativeRectangle bounds, int flags);

        /// <summary>
        /// Sends a native control message and waits for the control&apos;s result.
        /// </summary>
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern IntPtr SendMessageW(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

        /// <summary>
        /// Attaches appearance handling to just the supplied preview dialog.
        /// </summary>
        internal static void Apply(Form form, Mode mode) {
            if (mode != Mode.System) {
                new DialogFrame(form, mode);
            }
        }

        /// <summary>
        /// Captures the configured dialog, keeping composited rendering on an isolated desktop.
        /// </summary>
        /// <param name="createForm">Creates a new dialog on the thread used for capture.</param>
        /// <param name="defaultButton">The zero-based index of the initially selected action button.</param>
        /// <param name="appearance">The system or local frame selected for the dialog.</param>
        /// <returns>The captured bitmap that the caller owns and disposes.</returns>
        internal static Bitmap Render(FormFactory createForm, int defaultButton, Mode appearance) {
            if (appearance == Mode.WindowsBasic) {
                return RenderActiveForm(createForm, defaultButton, appearance);
            }
            return RenderOnDesktop(new ImageRenderer(() => {
                using (Form form = createForm()) {
                    int style = GetWindowLong(form.Handle, GWL_EXSTYLE);
                    SetWindowLong(form.Handle, GWL_EXSTYLE, style | WS_EX_NOACTIVATE);
                    form.Show();
                    return RenderForm(form, defaultButton, appearance);
                }
            }));
        }

        /// <summary>
        /// Captures a Windows Basic dialog after showing its active frame and initial button selection.
        /// </summary>
        /// <param name="createForm">Creates the temporary dialog shown during capture.</param>
        /// <param name="defaultButton">The zero-based index of the initially selected action button.</param>
        /// <param name="appearance">The local frame selected for the visible dialog.</param>
        /// <returns>The captured bitmap that the caller owns and disposes.</returns>
        private static Bitmap RenderActiveForm(FormFactory createForm, int defaultButton, Mode appearance) {
            Bitmap image = null;
            Exception error = null;
            using (Form form = createForm())
            using (System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 1 }) {
                timer.Tick += new EventHandler((sender, e) => {
                    timer.Stop();
                    try {
                        image = RenderForm(form, defaultButton, appearance);
                    } catch (Exception exception) {
                        error = exception;
                    } finally {
                        form.Close();
                    }
                });
                form.Shown += new EventHandler((sender, e) => timer.Start());
                form.ShowDialog();
            }
            if (error != null) {
                throw new InvalidOperationException("Could not capture the active message dialog.", error);
            }
            if (image == null) {
                throw new InvalidOperationException("The active message dialog produced no image.");
            }
            return image;
        }

        /// <summary>
        /// Prepares the dialog's child windows and default action before capturing the selected appearance.
        /// </summary>
        /// <param name="form">The dialog to prepare and capture.</param>
        /// <param name="defaultButton">The zero-based index of the initially selected action button.</param>
        /// <param name="appearance">The system or local frame selected for the dialog.</param>
        /// <returns>The captured bitmap that the caller owns and disposes.</returns>
        private static Bitmap RenderForm(Form form, int defaultButton, Mode appearance) {
            PrepareRenderControls(form);
            List<Button> actions = new List<Button>();
            foreach (Control control in form.Controls) {
                Button button = control as Button;
                if (button != null && button.DialogResult != DialogResult.None) {
                    actions.Add(button);
                }
            }
            if (actions.Count != 0) {
                int index = actions.Count - 1 - defaultButton;
                if (index < 0 || index >= actions.Count) {
                    index = actions.Count - 1;
                }
                form.AcceptButton = actions[index];
            }
            return CaptureWindow(form.Handle, appearance);
        }

        /// <summary>
        /// Creates the native child windows before capturing the dialog.
        /// </summary>
        private static void PrepareRenderControls(Control control) {
            if (control.Handle == IntPtr.Zero) {
                throw new InvalidOperationException("The preview window could not be created.");
            }
            foreach (Control child in control.Controls) {
                PrepareRenderControls(child);
            }
            control.PerformLayout();
        }

        /// <summary>
        /// Captures a genuine native message box with the selected active frame.
        /// </summary>
        /// <param name="text">The message shown in the native dialog.</param>
        /// <param name="caption">The native dialog's title.</param>
        /// <param name="buttons">The native button combination.</param>
        /// <param name="icon">The native message icon.</param>
        /// <param name="defaultButton">The action button initially selected by the native dialog.</param>
        /// <param name="appearance">The system or local frame selected for the dialog.</param>
        /// <returns>The captured bitmap that the caller owns and disposes.</returns>
        internal static Bitmap RenderMessageBox(string text, string caption, MessageBoxButtons buttons,
                MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, Mode appearance) {
            ImageRenderer render = new ImageRenderer(() => {
                Bitmap image = null;
                try {
                    ShowMessageBox(null, text, caption, buttons, icon, defaultButton, appearance,
                        new WindowCapture(window => image = CaptureWindow(window, appearance)));
                    return image;
                } catch {
                    if (image != null) {
                        image.Dispose();
                    }
                    throw;
                }
            });
            return appearance == Mode.WindowsBasic ? render() : RenderOnDesktop(render);
        }

        /// <summary>
        /// Runs the renderer on a dedicated thread and a desktop that never becomes the input desktop.
        /// </summary>
        /// <param name="render">Creates and captures the temporary dialog on the worker thread.</param>
        /// <returns>The captured bitmap that the caller owns and disposes.</returns>
        private static Bitmap RenderOnDesktop(ImageRenderer render) {
            Bitmap image = null;
            Exception error = null;
            IntPtr desktop = IntPtr.Zero;
            Thread worker = new Thread(new ThreadStart(() => {
                desktop = CreateDesktopW("MessageFormCapture_" + Guid.NewGuid().ToString("N"),
                    IntPtr.Zero, IntPtr.Zero, 0, CaptureDesktopAccess, IntPtr.Zero);
                if (desktop == IntPtr.Zero) {
                    error = new Win32Exception(Marshal.GetLastWin32Error());
                    return;
                }
                try {
                    if (!SetThreadDesktop(desktop)) {
                        throw new Win32Exception(Marshal.GetLastWin32Error());
                    }
                    image = render();
                } catch (Exception exception) {
                    error = exception;
                }
            }));
            worker.SetApartmentState(ApartmentState.MTA);
            worker.Start();
            worker.Join();
            if (desktop != IntPtr.Zero && !CloseDesktop(desktop)) {
                System.Diagnostics.Trace.TraceWarning("Closing render desktop: {0}",
                    Marshal.GetLastWin32Error());
            }
            if (error != null) {
                if (image != null) {
                    image.Dispose();
                }
                throw new InvalidOperationException("Could not capture the message dialog.", error);
            }
            if (image == null) {
                throw new InvalidOperationException("The message dialog produced no image.");
            }
            return image;
        }

        /// <summary>
        /// Captures the active native frame and controls using the selected rendering path.
        /// </summary>
        /// <param name="window">The native dialog window to capture.</param>
        /// <param name="appearance">The selected frame and corresponding capture method.</param>
        /// <returns>The captured visible frame and client area in a bitmap owned by the caller.</returns>
        private static Bitmap CaptureWindow(IntPtr window, Mode appearance) {
            if (appearance == Mode.WindowsBasic && !SetForegroundWindow(window)) {
                throw new InvalidOperationException("The message dialog could not be activated for capture.");
            }
            int style = GetWindowLong(window, GWL_EXSTYLE);
            SetWindowLong(window, GWL_EXSTYLE, style | WS_EX_NOACTIVATE);
            if (!SetWindowPos(window, IntPtr.Zero, 0, 0, 0, 0,
                    SWP_NOSIZE | SWP_NOMOVE | SWP_NOZORDER | SWP_NOACTIVATE | SWP_SHOWWINDOW)) {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }
            RedrawWindow(window, IntPtr.Zero, IntPtr.Zero, RedrawCapture);
            SendMessageW(window, WM_NCACTIVATE, new IntPtr(1), IntPtr.Zero);
            if (Environment.OSVersion.Version.Major >= 6) {
                int result = DwmFlush();
                if (result < 0) {
                    System.Diagnostics.Trace.TraceInformation("DWM capture flush returned 0x{0:X8}.", result);
                }
            }
            NativeRectangle bounds;
            if (!GetWindowRect(window, out bounds)) {
                throw new Win32Exception();
            }
            Rectangle captureBounds = GetCaptureBounds(window, bounds, appearance);
            using (Bitmap image = new Bitmap(bounds.Right - bounds.Left, bounds.Bottom - bounds.Top,
                    PixelFormat.Format32bppRgb)) {
                using (Graphics graphics = Graphics.FromImage(image)) {
                    IntPtr context = graphics.GetHdc();
                    try {
                        if (appearance == Mode.WindowsBasic) {
                            CaptureBasicWindow(window, context, image.Size);
                        } else if (appearance == Mode.System) {
                            if (!PrintWindow(window, context, PW_RENDERFULLCONTENT)) {
                                throw new InvalidOperationException(
                                    "The window image could not be captured.");
                            }
                        } else {
                            SendMessageW(window, WM_PRINT, context, new IntPtr(PrintWindowRegions));
                        }
                    } finally {
                        graphics.ReleaseHdc(context);
                    }
                }
                return image.Clone(captureBounds, PixelFormat.Format32bppRgb);
            }
        }

        /// <summary>
        /// Copies the active Windows Basic window surface, including its nonclient frame, into the target.
        /// </summary>
        /// <param name="window">The foreground dialog on the input desktop.</param>
        /// <param name="context">The destination device context.</param>
        /// <param name="size">The dimensions of the complete window image.</param>
        private static void CaptureBasicWindow(IntPtr window, IntPtr context, Size size) {
            IntPtr source = GetWindowDC(window);
            if (source == IntPtr.Zero) {
                throw new InvalidOperationException("The active window surface is unavailable.");
            }
            try {
                if (!BitBlt(context, 0, 0, size.Width, size.Height, source, 0, 0, 0x00CC0020)) {
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                }
            } finally {
                ReleaseDC(window, source);
            }
        }

        /// <summary>
        /// Calculates the visible frame bounds using the window's current DPI coordinate transformation.
        /// </summary>
        /// <param name="window">The native dialog whose visible frame is measured.</param>
        /// <param name="bounds">The complete window rectangle in logical screen coordinates.</param>
        /// <param name="appearance">The selected frame that determines whether DWM cropping applies.</param>
        /// <returns>The visible frame rectangle relative to the complete window image.</returns>
        private static Rectangle GetCaptureBounds(IntPtr window, NativeRectangle bounds, Mode appearance) {
            Rectangle complete = new Rectangle(0, 0, bounds.Right - bounds.Left, bounds.Bottom - bounds.Top);
            if (appearance != Mode.System || Environment.OSVersion.Version.Major < 6) {
                return complete;
            }
            NativeRectangle visible;
            int size = Marshal.SizeOf(typeof(NativeRectangle));
            int result = DwmGetWindowAttribute(window, DWMWA_EXTENDED_FRAME_BOUNDS, out visible, size);
            if (result < 0) {
                System.Diagnostics.Trace.TraceInformation("DWM capture bounds returned 0x{0:X8}.", result);
                return complete;
            }
            Point topLeft = new Point(visible.Left, visible.Top);
            Point bottomRight = new Point(visible.Right, visible.Bottom);
            bool converted;
            try {
                converted = PhysicalToLogicalPointForPerMonitorDPI(window, ref topLeft)
                    && PhysicalToLogicalPointForPerMonitorDPI(window, ref bottomRight);
            } catch (EntryPointNotFoundException exception) {
                System.Diagnostics.Trace.TraceInformation("Using legacy frame coordinates: {0}", exception);
                converted = PhysicalToLogicalPoint(window, ref topLeft)
                    && PhysicalToLogicalPoint(window, ref bottomRight);
            }
            if (!converted) {
                throw new InvalidOperationException("The window frame coordinates could not be converted.");
            }
            Rectangle cropped = Rectangle.FromLTRB(topLeft.X - bounds.Left, topLeft.Y - bounds.Top,
                bottomRight.X - bounds.Left, bottomRight.Y - bounds.Top);
            if (cropped.Width <= 0 || cropped.Height <= 0 || !complete.Contains(cropped)) {
                throw new InvalidOperationException("The window frame bounds are invalid.");
            }
            return cropped;
        }

        /// <summary>
        /// Applies the selected appearance only to the native MessageBox opened by this call.
        /// </summary>
        internal static DialogResult ShowMessageBox(IWin32Window owner, string text, string caption,
                MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton,
                Mode appearance) {
            return ShowMessageBox(owner, text, caption, buttons, icon, defaultButton, appearance, null);
        }

        /// <summary>
        /// Installs the scoped hook before creating the dialog or requesting its image.
        /// </summary>
        private static DialogResult ShowMessageBox(IWin32Window owner, string text, string caption,
                MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton,
                Mode appearance, WindowCapture capture) {
            DialogFrame applied = null;
            Exception captureError = null;
            IntPtr capturedWindow = IntPtr.Zero;
            bool visibleCapture = capture != null && appearance == Mode.WindowsBasic;
            bool matched = false;
            System.Windows.Forms.Timer timer = null;
            if (visibleCapture) {
                timer = new System.Windows.Forms.Timer { Interval = 1 };
                timer.Tick += new EventHandler((sender, e) => {
                    timer.Stop();
                    try {
                        capture(capturedWindow);
                    } catch (Exception exception) {
                        captureError = exception;
                        System.Diagnostics.Trace.TraceError("Native message box capture: {0}", exception);
                    } finally {
                        CloseCapturedMessageBox(capturedWindow);
                    }
                });
            }
            CbtHook callback = new CbtHook((code, window, data) => {
                if (capture != null && !visibleCapture) {
                    if (code == HCBT_SETFOCUS) {
                        return new IntPtr(1);
                    }
                    if (code == HCBT_CREATEWND && WindowHasClass(window, "#32770")) {
                        IntPtr creation = Marshal.ReadIntPtr(data);
                        int offset = Marshal.OffsetOf(typeof(NativeCreation), "ExtendedStyle").ToInt32();
                        int flags = Marshal.ReadInt32(creation, offset);
                        Marshal.WriteInt32(creation, offset, flags | WS_EX_NOACTIVATE);
                    }
                }
                if (code != HCBT_ACTIVATE || matched || !WindowHasClass(window, "#32770")) {
                    return CallNextHookEx(IntPtr.Zero, code, window, data);
                }
                matched = true;
                try {
                    if (appearance != Mode.System) {
                        applied = new DialogFrame(null, appearance);
                        applied.ApplyWindow(window);
                    }
                    if (capture == null) {
                        CenterMessageBoxAtOrigin(window, owner);
                    } else if (visibleCapture) {
                        CenterMessageBoxAtOrigin(window, owner);
                        capturedWindow = window;
                        timer.Start();
                    } else {
                        capture(window);
                    }
                } catch (Exception exception) {
                    captureError = exception;
                    System.Diagnostics.Trace.TraceError("Native message box appearance: {0}", exception);
                }
                if (capture != null && (!visibleCapture || captureError != null)) {
                    CloseCapturedMessageBox(window);
                    return new IntPtr(1);
                }
                return CallNextHookEx(IntPtr.Zero, code, window, data);
            });
            IntPtr hook = SetWindowsHookEx(WH_CBT, callback, IntPtr.Zero, GetCurrentThreadId());
            if (hook == IntPtr.Zero) {
                int error = Marshal.GetLastWin32Error();
                if (capture != null) {
                    throw new Win32Exception(error);
                }
                System.Diagnostics.Trace.TraceWarning("Installing message box hook: {0}", error);
            }
            try {
                DialogResult result = MessageBox.Show(owner, text, caption, buttons, icon, defaultButton);
                if (capture != null && captureError != null) {
                    throw new InvalidOperationException("Native message box capture failed.", captureError);
                }
                return result;
            } finally {
                timer?.Dispose();
                if (hook != IntPtr.Zero && !UnhookWindowsHookEx(hook)) {
                    System.Diagnostics.Trace.TraceWarning("Removing message box hook: {0}",
                        Marshal.GetLastWin32Error());
                }
                GC.KeepAlive(callback);
                GC.KeepAlive(applied);
            }
        }

        /// <summary>
        /// Ends the temporary native message box after capture and records any close failure.
        /// </summary>
        /// <param name="window">The captured native dialog to close.</param>
        private static void CloseCapturedMessageBox(IntPtr window) {
            if (!EndDialog(window, new IntPtr(IDOK))) {
                System.Diagnostics.Trace.TraceWarning("Closing captured message box: {0}",
                    Marshal.GetLastWin32Error());
            }
        }

        /// <summary>
        /// Centers a native message box that would otherwise open at the desktop origin.
        /// </summary>
        private static void CenterMessageBoxAtOrigin(IntPtr window, IWin32Window owner) {
            NativeRectangle bounds;
            if (!GetWindowRect(window, out bounds) || bounds.Left != 0 || bounds.Top != 0) {
                return;
            }
            Rectangle workArea = Screen.FromHandle(owner == null ? window : owner.Handle).WorkingArea;
            int x = workArea.Left + Math.Max(0, workArea.Width - (bounds.Right - bounds.Left)) / 2;
            int y = workArea.Top + Math.Max(0, workArea.Height - (bounds.Bottom - bounds.Top)) / 2;
            if (!SetWindowPos(window, IntPtr.Zero, x, y, 0, 0, SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE)) {
                System.Diagnostics.Trace.TraceWarning("Centering native message box: {0}",
                    Marshal.GetLastWin32Error());
            }
        }

        /// <summary>
        /// Checks a native window class by name on the current thread.
        /// </summary>
        private static bool WindowHasClass(IntPtr window, string name) {
            StringBuilder buffer = new StringBuilder(32);
            return GetClassNameW(window, buffer, buffer.Capacity) != 0
                && string.Equals(buffer.ToString(), name, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Uses the classic palettes and caption metrics without changing the dialog font.
        /// </summary>
        private DialogFrame(Form form, Mode mode) {
            this.form = form;
            this.mode = mode;
            bool classic = mode == Mode.WindowsClassic;
            face = classic ? Color.FromArgb(192, 192, 192) : Color.FromArgb(212, 208, 200);
            activeStart = classic ? Color.Navy : Color.FromArgb(10, 36, 106);
            activeEnd = classic ? Color.FromArgb(16, 132, 208) : Color.FromArgb(166, 202, 240);
            inactiveEnd = classic ? Color.FromArgb(181, 181, 181) : face;
            if (mode != Mode.WindowsBasic) {
                int caption;
                using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero)) {
                    caption = (int)Math.Round(ClassicCaptionHeight * graphics.DpiY / DefaultDpi);
                    nativeFontHeight = -(int)Math.Round(NativeFontSize * graphics.DpiY / PointsPerInch);
                }
                classicFamily = classic ? "MS Sans Serif" : "Tahoma";
                border = SystemInformation.FixedFrameBorderSize;
                edge = SystemInformation.Border3DSize;
                int line = SystemInformation.BorderSize.Height;
                separator = line;
                captionHeight = caption + line;
                Size nativeButton = SystemInformation.SmallCaptionButtonSize;
                int width = (int)Math.Round((double)nativeButton.Width * caption / nativeButton.Height);
                captionButton = new Size(Math.Max(1, width - edge.Width),
                    Math.Max(1, caption - 2 * edge.Height));
                palette = new ColorMap[] {
                    new ColorMap { OldColor = SystemColors.Control, NewColor = face },
                    new ColorMap { OldColor = SystemColors.ControlLight, NewColor = face },
                    new ColorMap { OldColor = SystemColors.ControlLightLight, NewColor = Color.White },
                    new ColorMap { OldColor = SystemColors.ControlDark, NewColor = Color.Gray },
                    new ColorMap {
                        OldColor = SystemColors.ControlDarkDark,
                        NewColor = classic ? Color.Black : Color.FromArgb(64, 64, 64)
                    }
                };
                if (form != null) {
                    Size clientSize = form.ClientSize;
                    form.AutoSize = false;
                    form.MinimumSize = Size.Empty;
                    form.ClientSize = clientSize;
                    ApplyControlColors(form);
                }
            }
            if (form != null) {
                form.HandleCreated += new EventHandler(OnHandleCreated);
                if (form.IsHandleCreated) {
                    ApplyWindow(form.Handle);
                }
            }
        }

        /// <summary>
        /// Reapplies the local appearance after WinForms recreates the window handle.
        /// </summary>
        private void OnHandleCreated(object sender, EventArgs e) {
            ApplyWindow(form.Handle);
        }

        /// <summary>
        /// Disables composited nonclient rendering and fits the classic frame around the existing client.
        /// </summary>
        private void ApplyWindow(IntPtr handle) {
            if (Environment.OSVersion.Version.Major >= 6) {
                int policy = DWMNCRP_DISABLED;
                int result = DwmSetWindowAttribute(handle, DWMWA_NCRENDERING_POLICY, ref policy, sizeof(int));
                if (result < 0) {
                    System.Diagnostics.Trace.TraceInformation("DWM frame policy returned 0x{0:X8}.", result);
                }
            }
            if (mode == Mode.WindowsBasic) {
                return;
            }
            if (Application.RenderWithVisualStyles) {
                SetWindowTheme(handle, string.Empty, string.Empty);
            }
            NativeRectangle client;
            if (!GetClientRect(handle, out client)) {
                return;
            }
            active = GetActiveWindow() == handle;
            faceBrush = CreateSolidBrush(ColorTranslator.ToWin32(face));
            captionFont = BuildFont(IntPtr.Zero, null, classicFamily, nativeFontHeight, FW_BOLD);
            AssignHandle(handle);
            if (form == null) {
                int style = GetWindowLong(handle, GWL_STYLE);
                SetWindowLong(handle, GWL_STYLE, style | WS_CLIPCHILDREN);
                controls.Clear();
                IntPtr child = GetWindow(handle, GW_CHILD);
                while (child != IntPtr.Zero) {
                    if (WindowHasClass(child, "Button")) {
                        PaletteControl button = new PaletteControl(child, palette, classicFamily,
                            nativeFontHeight);
                        controls.Add(button);
                    } else if (WindowHasClass(child, "Static")) {
                        controls.Add(new PaletteControl(child, null, classicFamily, nativeFontHeight));
                    }
                    child = GetWindow(child, GW_HWNDNEXT);
                }
            }
            int width = client.Right + 2 * border.Width;
            int height = client.Bottom + captionHeight + 2 * border.Height;
            if (!SetWindowPos(handle, IntPtr.Zero, 0, 0, width, height,
                    SWP_NOMOVE | SWP_NOZORDER | SWP_NOACTIVATE | SWP_FRAMECHANGED)) {
                System.Diagnostics.Trace.TraceWarning("Changing preview frame: {0}",
                    Marshal.GetLastWin32Error());
            }
            RedrawWindow(handle, IntPtr.Zero, IntPtr.Zero, RedrawNonClient);
        }

        /// <summary>
        /// Applies the palette to this dialog and its native buttons.
        /// </summary>
        private void ApplyControlColors(Control control) {
            Button button = control as Button;
            Label label = control as Label;
            if (button != null) {
                button.FlatStyle = FlatStyle.System;
                controls.Add(new PaletteControl(button, palette));
            } else if (label != null) {
                label.FlatStyle = FlatStyle.System;
                controls.Add(new PaletteControl(label, null));
            } else if (control is Panel || control == form) {
                control.BackColor = face;
            }
            foreach (Control child in control.Controls) {
                ApplyControlColors(child);
            }
        }

        /// <summary>
        /// Supplies a compact nonclient area and keeps caption painting and hit testing together.
        /// </summary>
        protected override void WndProc(ref Message message) {
            switch (message.Msg) {
                case WM_DRAWITEM:
                    DrawItem item = (DrawItem)Marshal.PtrToStructure(message.LParam, typeof(DrawItem));
                    if (item.Type == ODT_BUTTON && PaintButton(item)) {
                        message.Result = new IntPtr(1);
                        return;
                    }
                    break;
                case WM_PAINT:
                    if (form == null && faceBrush != IntPtr.Zero) {
                        PaintNativeClient(message.WParam);
                        message.Result = IntPtr.Zero;
                        return;
                    }
                    break;
                case WM_ERASEBKGND:
                    if (form == null && faceBrush != IntPtr.Zero) {
                        message.Result = new IntPtr(FillNativeClient(message.WParam));
                        return;
                    }
                    break;
                case WM_CTLCOLORDLG:
                case WM_CTLCOLORSTATIC:
                    if (faceBrush != IntPtr.Zero) {
                        SetBkColor(message.WParam, ColorTranslator.ToWin32(face));
                        message.Result = faceBrush;
                        return;
                    }
                    break;
                case WM_NCDESTROY:
                    if (faceBrush != IntPtr.Zero) {
                        DeleteObject(faceBrush);
                        faceBrush = IntPtr.Zero;
                    }
                    if (captionFont != IntPtr.Zero) {
                        DeleteObject(captionFont);
                        captionFont = IntPtr.Zero;
                    }
                    break;
                case WM_NCCALCSIZE:
                    NativeRectangle client = (NativeRectangle)Marshal.PtrToStructure(message.LParam,
                        typeof(NativeRectangle));
                    client.Left += border.Width;
                    client.Top += border.Height + captionHeight;
                    client.Right = Math.Max(client.Left, client.Right - border.Width);
                    client.Bottom = Math.Max(client.Top, client.Bottom - border.Height);
                    Marshal.StructureToPtr(client, message.LParam, false);
                    message.Result = IntPtr.Zero;
                    return;
                case WM_NCHITTEST:
                    int hit = HitTest(ScreenPoint(message.LParam));
                    if (hit != 0) {
                        message.Result = new IntPtr(hit);
                        return;
                    }
                    break;
                case WM_NCPAINT:
                    PaintFrame();
                    message.Result = IntPtr.Zero;
                    return;
                case WM_NCMOUSEMOVE:
                case WM_NCMOUSELEAVE:
                case WM_NCUAHDRAWCAPTION:
                case WM_NCUAHDRAWFRAME:
                    message.Result = IntPtr.Zero;
                    return;
                case WM_NCACTIVATE:
                    active = message.WParam != IntPtr.Zero;
                    message.LParam = new IntPtr(-1);
                    base.WndProc(ref message);
                    PaintFrame();
                    return;
                case WM_NCLBUTTONDOWN:
                case WM_NCLBUTTONDBLCLK:
                    int button = message.WParam.ToInt32();
                    if (button == HTCLOSE || button == HTHELP) {
                        if (button != HTCLOSE || CanClose()) {
                            pressed = button;
                            held = true;
                            SetCapture(Handle);
                            PaintFrame();
                        }
                        message.Result = IntPtr.Zero;
                        return;
                    }
                    break;
                case WM_MOUSEMOVE:
                case WM_LBUTTONUP:
                    if (pressed != 0) {
                        TrackCaptionButton(ScreenPoint(message.LParam), message.Msg == WM_LBUTTONUP);
                        message.Result = IntPtr.Zero;
                        return;
                    }
                    break;
                case WM_CANCELMODE:
                case WM_CAPTURECHANGED:
                    CancelPress();
                    break;
                case WM_SETTEXT:
                    base.WndProc(ref message);
                    PaintFrame();
                    return;
                case WM_PRINT:
                    base.WndProc(ref message);
                    if ((message.LParam.ToInt64() & PRF_NONCLIENT) != 0) {
                        PaintFrame(message.WParam, true);
                    }
                    return;
            }
            base.WndProc(ref message);
        }

        /// <summary>
        /// Paints the text area and action-button area with the same classic background brush.
        /// </summary>
        private void PaintNativeClient(IntPtr suppliedContext) {
            if (suppliedContext != IntPtr.Zero) {
                FillNativeClient(suppliedContext);
                return;
            }
            PaintData paint;
            IntPtr context = BeginPaint(Handle, out paint);
            try {
                if (context != IntPtr.Zero) {
                    FillNativeClient(context);
                }
            } finally {
                EndPaint(Handle, ref paint);
            }
        }

        /// <summary>
        /// Fills the native dialog background without painting over its child controls.
        /// </summary>
        private int FillNativeClient(IntPtr context) {
            NativeRectangle client;
            if (!GetClientRect(Handle, out client)) {
                return 0;
            }
            return FillRect(context, ref client, faceBrush);
        }

        /// <summary>
        /// Dispatches a native owner-draw notification to the button that requested it.
        /// </summary>
        private bool PaintButton(DrawItem item) {
            foreach (PaletteControl control in controls) {
                if (control.Handle == item.Window && control.PaintButton(item)) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Decodes the signed coordinates carried by a native mouse message.
        /// </summary>
        private static Point ScreenPoint(IntPtr parameter) {
            int coordinates = unchecked((int)parameter.ToInt64());
            return new Point(unchecked((short)coordinates), unchecked((short)(coordinates >> 16)));
        }

        /// <summary>
        /// Uses the same compact rectangles for input as for drawing.
        /// </summary>
        private int HitTest(Point point) {
            NativeRectangle window;
            if (!GetWindowRect(Handle, out window)) {
                return 0;
            }
            point.Offset(-window.Left, -window.Top);
            int width = window.Right - window.Left;
            int height = window.Bottom - window.Top;
            if (point.X < 0 || point.Y < 0 || point.X >= width || point.Y >= height) {
                return 0;
            }
            Rectangle caption = CaptionBounds(width);
            if (caption.Contains(point)) {
                bool controlBox = HasControlBox();
                if (controlBox && CloseBounds(caption).Contains(point)) {
                    return HTCLOSE;
                }
                if (controlBox && HasHelpButton() && HelpBounds(caption).Contains(point)) {
                    return HTHELP;
                }
                return HTCAPTION;
            }
            if (point.X < border.Width
                    || point.X >= width - border.Width
                    || point.Y < border.Height
                    || point.Y >= height - border.Height) {
                return HTBORDER;
            }
            return 0;
        }

        /// <summary>
        /// Tracks press and release without invoking a second renderer for the caption buttons.
        /// </summary>
        private void TrackCaptionButton(Point clientPoint, bool released) {
            Point screen = clientPoint;
            ClientToScreen(Handle, ref screen);
            bool inside = HitTest(screen) == pressed;
            if (released) {
                IntPtr point = new IntPtr((screen.X & 0xFFFF) | screen.Y << 16);
                if (inside && pressed == HTCLOSE && CanClose()) {
                    IntPtr window = Handle;
                    ReleasePressedButton();
                    SendMessageW(window, WM_SYSCOMMAND, new IntPtr(SC_CLOSE), point);
                    if (Handle == window
                            && IsWindowVisible(window)
                            && (form == null || form.DialogResult == DialogResult.None)) {
                        PaintFrame();
                    }
                } else {
                    bool showHelp = inside && pressed == HTHELP;
                    CancelPress();
                    if (showHelp) {
                        PostMessage(Handle, WM_SYSCOMMAND, new IntPtr(SC_CONTEXTHELP), point);
                    }
                }
            } else if (inside != held) {
                held = inside;
                PaintFrame();
            }
        }

        /// <summary>
        /// Restores the appearance of a caption button when its press is canceled.
        /// </summary>
        private void CancelPress() {
            if (pressed != 0) {
                ReleasePressedButton();
                PaintFrame();
            }
        }

        /// <summary>
        /// Releases this caption button's mouse capture before running a window command.
        /// </summary>
        private void ReleasePressedButton() {
            pressed = 0;
            held = false;
            if (GetCapture() == Handle) {
                ReleaseCapture();
            }
        }

        /// <summary>
        /// Reads the caption-button styles from the actual dialog window.
        /// </summary>
        private bool HasControlBox() {
            return (GetWindowLong(Handle, GWL_STYLE) & WS_SYSMENU) != 0;
        }

        /// <summary>
        /// Checks whether the dialog requests a context-help caption button.
        /// </summary>
        private bool HasHelpButton() {
            return (GetWindowLong(Handle, GWL_EXSTYLE) & WS_EX_CONTEXTHELP) != 0;
        }

        /// <summary>
        /// Checks whether the Close command is enabled in the dialog&apos;s system menu.
        /// </summary>
        private bool CanClose() {
            IntPtr menu = GetSystemMenu(Handle, false);
            return (GetMenuState(menu, SC_CLOSE, 0) & DisabledMenu) == 0;
        }

        /// <summary>
        /// Gets the caption and its system-edge insets in window coordinates.
        /// </summary>
        private Rectangle CaptionBounds(int width) {
            return new Rectangle(border.Width, border.Height, Math.Max(0, width - 2 * border.Width),
                captionHeight);
        }

        /// <summary>
        /// Calculates the close-button rectangle within the local caption.
        /// </summary>
        private Rectangle CloseBounds(Rectangle caption) {
            return new Rectangle(caption.Right - edge.Width - captionButton.Width, caption.Top + edge.Height,
                captionButton.Width, captionButton.Height);
        }

        /// <summary>
        /// Calculates the help-button rectangle beside the local close button.
        /// </summary>
        private Rectangle HelpBounds(Rectangle caption) {
            Rectangle button = CloseBounds(caption);
            button.Offset(-button.Width - edge.Width, 0);
            return button;
        }

        /// <summary>
        /// Repaints the local nonclient frame on the preview window.
        /// </summary>
        private void PaintFrame() {
            IntPtr handle = Handle;
            IntPtr context = GetWindowDC(handle);
            if (context == IntPtr.Zero) {
                return;
            }
            try {
                PaintFrame(context, active);
            } finally {
                ReleaseDC(handle, context);
            }
        }

        /// <summary>
        /// Draws the same frame onto the window and onto exported bitmaps.
        /// </summary>
        private void PaintFrame(IntPtr context, bool selected) {
            NativeRectangle window;
            if (context == IntPtr.Zero || !GetWindowRect(Handle, out window)) {
                return;
            }
            int width = window.Right - window.Left;
            int height = window.Bottom - window.Top;
            Rectangle caption = CaptionBounds(width);
            if (caption.Width <= 0 || height <= caption.Bottom) {
                return;
            }
            using (Bitmap frame = new Bitmap(width, height, PixelFormat.Format32bppRgb)) {
                using (Graphics buffer = Graphics.FromImage(frame)) {
                    DrawFrame(buffer, caption, new Size(width, height), selected);
                }
                using (Graphics graphics = Graphics.FromHdc(context)) {
                    Rectangle client = Rectangle.FromLTRB(caption.Left, caption.Bottom, caption.Right,
                        height - border.Height);
                    graphics.ExcludeClip(client);
                    graphics.DrawImageUnscaled(frame, 0, 0);
                }
            }
        }

        /// <summary>
        /// Composes the caption and bevel before copying the nonclient pixels to the target.
        /// </summary>
        private void DrawFrame(Graphics graphics, Rectangle caption, Size size, bool selected) {
            Rectangle gradientBounds = new Rectangle(caption.X, caption.Y, caption.Width,
                caption.Height - separator);
            int width = size.Width;
            int height = size.Height;
            using (SolidBrush borderBrush = new SolidBrush(face)) {
                graphics.FillRectangle(borderBrush, 0, 0, width, caption.Bottom);
                graphics.FillRectangle(borderBrush, 0, caption.Bottom, border.Width, height - caption.Bottom);
                graphics.FillRectangle(borderBrush, caption.Right, caption.Bottom, border.Width,
                    height - caption.Bottom);
                graphics.FillRectangle(borderBrush, 0, height - border.Height, width, border.Height);
                DrawRaisedFrame(graphics, width, height);
                DrawCaptionGradient(graphics, gradientBounds, selected ? activeStart : Color.Gray,
                    selected ? activeEnd : inactiveEnd);
                Rectangle text = gradientBounds;
                text.Inflate(-edge.Width, 0);
                if (HasControlBox()) {
                    Rectangle close = CloseBounds(caption);
                    int state = CanClose() ? DFCS_CAPTIONCLOSE : DFCS_CAPTIONCLOSE | DFCS_INACTIVE;
                    DrawCaptionButton(graphics, close, state, HTCLOSE);
                    Rectangle first = close;
                    if (HasHelpButton()) {
                        first = HelpBounds(caption);
                        DrawCaptionButton(graphics, first, DFCS_CAPTIONHELP, HTHELP);
                    }
                    text.Width = Math.Max(0, first.Left - edge.Width - text.Left);
                }
                DrawTitle(graphics, text, selected ? Color.White : face);
            }
        }

        /// <summary>
        /// Fills the title bar with the native horizontal gradient used for classic captions.
        /// </summary>
        private static void DrawCaptionGradient(Graphics graphics, Rectangle bounds, Color first,
                Color last) {
            GradientVertex[] vertices = {
                new GradientVertex(bounds.Left, bounds.Top, first),
                new GradientVertex(bounds.Right, bounds.Bottom, last)
            };
            GradientRectangle rectangle = new GradientRectangle { UpperLeft = 0, LowerRight = 1 };
            IntPtr context = graphics.GetHdc();
            try {
                if (!GradientFill(context, vertices, (uint)vertices.Length, ref rectangle, 1,
                        GRADIENT_FILL_RECT_H)) {
                    System.Diagnostics.Trace.TraceWarning("Drawing the classic caption gradient failed.");
                }
            } finally {
                graphics.ReleaseHdc(context);
            }
        }

        /// <summary>
        /// Draws the caption with the local GDI font, preserving the previous device-context state.
        /// </summary>
        private void DrawTitle(Graphics graphics, Rectangle bounds, Color color) {
            DrawText(graphics, bounds, CaptionText(), captionFont, color, DrawCaptionText);
        }

        /// <summary>
        /// Paints text using the same unsmoothed GDI font for screen and bitmap rendering.
        /// </summary>
        private static void DrawText(Graphics graphics, Rectangle bounds, string text, IntPtr font,
                Color color, int flags) {
            if (font == IntPtr.Zero || bounds.Width <= 0) {
                return;
            }
            NativeRectangle rectangle = new NativeRectangle {
                Left = bounds.X,
                Top = bounds.Y,
                Right = bounds.Right,
                Bottom = bounds.Bottom
            };
            IntPtr context = graphics.GetHdc();
            IntPtr previous = SelectObject(context, font);
            int background = SetBkMode(context, TRANSPARENT);
            int textColor = SetTextColor(context, ColorTranslator.ToWin32(color));
            try {
                DrawTextW(context, text, text.Length, ref rectangle, flags);
            } finally {
                SetTextColor(context, textColor);
                SetBkMode(context, background);
                SelectObject(context, previous);
                graphics.ReleaseHdc(context);
            }
        }

        /// <summary>
        /// Keeps the managed font metrics and applies an explicit historical face only to native dialogs.
        /// </summary>
        private static IntPtr BuildFont(IntPtr source, Font fallback, string family, int height, int weight) {
            FontDescription description = new FontDescription();
            if (family != null) {
                description.Family = family;
                description.Height = height;
                description.Weight = weight;
                description.CharacterSet = DEFAULT_CHARSET;
            } else if (source == IntPtr.Zero
                    || GetObjectW(source, Marshal.SizeOf(typeof(FontDescription)), description) == 0) {
                fallback.ToLogFont(description);
            }
            description.Quality = NONANTIALIASED_QUALITY;
            return CreateFontIndirectW(description);
        }

        /// <summary>
        /// Reads the active caption without replacing the native dialog text.
        /// </summary>
        private string CaptionText() {
            if (form != null) {
                return form.Text;
            }
            return ReadWindowText(Handle);
        }

        /// <summary>
        /// Retrieves native captions without advancing the control's interaction state.
        /// </summary>
        private static string ReadWindowText(IntPtr window) {
            StringBuilder text = new StringBuilder(GetWindowTextLength(window) + 1);
            GetWindowTextW(window, text, text.Capacity);
            return text.ToString();
        }

        /// <summary>
        /// Draws the raised outer edge in the selected system palette.
        /// </summary>
        private void DrawRaisedFrame(Graphics graphics, int width, int height) {
            using (Pen light = new Pen(Color.White, SystemInformation.BorderSize.Width))
            using (Pen dark = new Pen(palette[4].NewColor, SystemInformation.BorderSize.Width))
            using (Pen shadow = new Pen(Color.Gray, SystemInformation.BorderSize.Width)) {
                graphics.DrawLine(light, 0, 0, width - 1, 0);
                graphics.DrawLine(light, 0, 0, 0, height - 1);
                graphics.DrawLine(dark, 0, height - 1, width - 1, height - 1);
                graphics.DrawLine(dark, width - 1, 0, width - 1, height - 1);
                graphics.DrawLine(shadow, 1, height - 2, width - 2, height - 2);
                graphics.DrawLine(shadow, width - 2, 1, width - 2, height - 2);
            }
        }

        /// <summary>
        /// Draws the system glyph and bevel into the same bounds in both button states.
        /// </summary>
        private void DrawCaptionButton(Graphics graphics, Rectangle bounds, int state, int hit) {
            using (Bitmap bitmap = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppRgb)) {
                using (Graphics buffer = Graphics.FromImage(bitmap)) {
                    NativeRectangle rectangle = new NativeRectangle {
                        Right = bounds.Width,
                        Bottom = bounds.Height
                    };
                    IntPtr context = buffer.GetHdc();
                    try {
                        DrawFrameControl(context, ref rectangle, DFC_CAPTION,
                            hit == pressed && held ? state | DFCS_PUSHED : state);
                    } finally {
                        buffer.ReleaseHdc(context);
                    }
                }
                DrawInPalette(graphics, bitmap, bounds, palette);
            }
        }

        /// <summary>
        /// Replaces the colors drawn by the native control without changing global system colors.
        /// </summary>
        private static void DrawInPalette(Graphics graphics, Bitmap bitmap, Rectangle bounds,
                ColorMap[] colors) {
            using (ImageAttributes attributes = new ImageAttributes()) {
                attributes.SetRemapTable(colors);
                graphics.DrawImage(bitmap, bounds, 0, 0, bitmap.Width, bitmap.Height, GraphicsUnit.Pixel,
                    attributes);
            }
        }

        /// <summary>
        /// Keeps native button and label rendering with local font quality and colors.
        /// </summary>
        private sealed class PaletteControl : NativeWindow {

            /// <summary>
            /// References the managed control associated with this native-window hook.
            /// </summary>
            private readonly Control control;

            /// <summary>
            /// Stores the image palette used to render the hooked native button.
            /// </summary>
            private readonly ColorMap[] colors;

            /// <summary>
            /// Stores the native control&apos;s requested font face, when overridden.
            /// </summary>
            private readonly string family;

            /// <summary>
            /// Stores the requested GDI font height for the hooked native control.
            /// </summary>
            private readonly int height;

            /// <summary>
            /// Owns the replacement GDI font selected for the hooked control.
            /// </summary>
            private IntPtr font;

            /// <summary>
            /// Records whether the hooked push button is the dialog&apos;s default action.
            /// </summary>
            private bool defaultAction;

            /// <summary>
            /// Attaches local palette or font rendering to a managed or native control.
            /// </summary>
            internal PaletteControl(Control control, ColorMap[] colors) {
                this.control = control;
                this.colors = colors;
                control.HandleCreated += new EventHandler(OnHandleCreated);
                if (control.IsHandleCreated) {
                    Attach(control.Handle);
                }
            }

            /// <summary>
            /// Attaches local palette or font rendering to a managed or native control.
            /// </summary>
            internal PaletteControl(IntPtr window, ColorMap[] colors, string family, int height) {
                this.colors = colors;
                this.family = family;
                this.height = height;
                Attach(window);
            }

            /// <summary>
            /// Attaches the native-window hook after the managed control creates its handle.
            /// </summary>
            private void OnHandleCreated(object sender, EventArgs e) {
                Attach(control.Handle);
            }

            /// <summary>
            /// Hooks a native control, selects local rendering, and reapplies its current font.
            /// </summary>
            private void Attach(IntPtr window) {
                if (Application.RenderWithVisualStyles) {
                    SetWindowTheme(window, string.Empty, string.Empty);
                }
                AssignHandle(window);
                if (colors != null) {
                    int style = GetWindowLong(window, GWL_STYLE);
                    SetDefaultAction(style);
                    if (SetWindowLong(window, GWL_STYLE, style & ~BS_TYPEMASK | BS_OWNERDRAW) == 0) {
                        System.Diagnostics.Trace.TraceWarning("Selecting owner-draw button style: {0}",
                            Marshal.GetLastWin32Error());
                    }
                }
                IntPtr original = SendMessageW(window, WM_GETFONT, IntPtr.Zero, IntPtr.Zero);
                SendMessageW(window, WM_SETFONT, original, new IntPtr(1));
            }

            /// <summary>
            /// Handles native font and owner-draw messages, then forwards other control messages.
            /// </summary>
            protected override void WndProc(ref Message message) {
                if (message.Msg == WM_SETFONT && (font == IntPtr.Zero || message.WParam != font)) {
                    IntPtr old = font;
                    font = BuildFont(message.WParam, control == null ? null : control.Font, family,
                        height, FW_NORMAL);
                    if (font != IntPtr.Zero) {
                        message.WParam = font;
                    }
                    base.WndProc(ref message);
                    if (old != IntPtr.Zero) {
                        DeleteObject(old);
                    }
                    return;
                }
                if (message.Msg == WM_NCDESTROY && font != IntPtr.Zero) {
                    DeleteObject(font);
                    font = IntPtr.Zero;
                }
                if (colors != null) {
                    switch (message.Msg) {
                        case WM_ERASEBKGND:
                            message.Result = new IntPtr(1);
                            return;
                        case WM_STYLECHANGING:
                            if (message.WParam.ToInt32() == GWL_STYLE) {
                                int style = Marshal.ReadInt32(message.LParam, sizeof(int));
                                SetDefaultAction(style);
                                int ownerStyle = style & ~BS_TYPEMASK | BS_OWNERDRAW;
                                Marshal.WriteInt32(message.LParam, sizeof(int), ownerStyle);
                            }
                            break;
                        case BM_SETSTYLE:
                            int buttonStyle = message.WParam.ToInt32();
                            SetDefaultAction(buttonStyle);
                            message.WParam = new IntPtr(buttonStyle & ~BS_TYPEMASK | BS_OWNERDRAW);
                            break;
                        case WM_GETDLGCODE:
                            base.WndProc(ref message);
                            int code = message.Result.ToInt32()
                                & ~(DLGC_DEFPUSHBUTTON | DLGC_UNDEFPUSHBUTTON);
                            int defaultCode = defaultAction ? DLGC_DEFPUSHBUTTON : DLGC_UNDEFPUSHBUTTON;
                            message.Result = new IntPtr(code | defaultCode);
                            return;
                    }
                }
                base.WndProc(ref message);
            }

            /// <summary>
            /// Remembers the default action separately from the owner-draw style.
            /// </summary>
            private void SetDefaultAction(int style) {
                int type = style & BS_TYPEMASK;
                if (type == BS_PUSHBUTTON || type == BS_DEFPUSHBUTTON) {
                    defaultAction = type == BS_DEFPUSHBUTTON;
                }
            }

            /// <summary>
            /// Draws the complete button once using the same local colors in every state.
            /// </summary>
            internal bool PaintButton(DrawItem item) {
                if (colors == null || item.Context == IntPtr.Zero) {
                    return false;
                }
                Rectangle bounds = Rectangle.FromLTRB(item.Bounds.Left, item.Bounds.Top,
                    item.Bounds.Right, item.Bounds.Bottom);
                if (bounds.Width <= 0 || bounds.Height <= 0) {
                    return true;
                }
                using (Bitmap bitmap = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppRgb)) {
                    using (Graphics buffer = Graphics.FromImage(bitmap)) {
                        DrawButton(buffer, new Rectangle(Point.Empty, bounds.Size), item.State);
                    }
                    using (Graphics graphics = Graphics.FromHdc(item.Context)) {
                        DrawInPalette(graphics, bitmap, bounds, colors);
                    }
                }
                return true;
            }

            /// <summary>
            /// Uses the native push-button bevel and projects the native state onto the cached font.
            /// </summary>
            private void DrawButton(Graphics graphics, Rectangle bounds, int state) {
                graphics.Clear(SystemColors.Control);
                bool pressed = (state & ODS_SELECTED) != 0;
                bool disabled = (state & ODS_DISABLED) != 0;
                Size line = SystemInformation.BorderSize;
                Size edge = SystemInformation.Border3DSize;
                if (defaultAction) {
                    graphics.DrawRectangle(Pens.Black, 0, 0, bounds.Width - 1, bounds.Height - 1);
                    bounds.Inflate(-line.Width, -line.Height);
                }
                NativeRectangle native = new NativeRectangle {
                    Left = bounds.Left,
                    Top = bounds.Top,
                    Right = bounds.Right,
                    Bottom = bounds.Bottom
                };
                int style = DFCS_BUTTONPUSH;
                if (pressed) {
                    style |= DFCS_PUSHED;
                }
                if (disabled) {
                    style |= DFCS_INACTIVE;
                }
                IntPtr context = graphics.GetHdc();
                try {
                    DrawFrameControl(context, ref native, DFC_BUTTON, style);
                } finally {
                    graphics.ReleaseHdc(context);
                }
                bounds.Inflate(-edge.Width - line.Width, -edge.Height - line.Height);
                if (pressed) {
                    bounds.Offset(line.Width, line.Height);
                }
                int flags = DrawButtonText;
                if ((state & ODS_NOACCEL) != 0) {
                    flags |= DT_HIDEPREFIX;
                }
                DrawText(graphics, bounds, ReadWindowText(Handle), font,
                    disabled ? SystemColors.GrayText : Color.Black, flags);
                if ((state & (ODS_FOCUS | ODS_NOFOCUSRECT)) == ODS_FOCUS) {
                    ControlPaint.DrawFocusRectangle(graphics, bounds, Color.Black, SystemColors.Control);
                }
            }
        }
    }
}
