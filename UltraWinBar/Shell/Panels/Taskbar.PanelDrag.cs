using ManagedShell.AppBar;
using ManagedShell.Common.Logging;
using ManagedShell.Interop;
using UltraWinBar.Utilities;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Application = System.Windows.Application;

namespace UltraWinBar
{
    public partial class Taskbar
    {
        #region Unlocked taskbar drag hook
        // A drag is a drag only while the primary button is held. The handler of a press can run late (the UI thread was busy, as it is
        // soon after the start), after the button was released, and the hook it installs then never sees the release: the drag would
        // follow the pointer, with the resize arrows, with no button pressed. So the button is looked at when the drag would start, after
        // the hook is in, and at every move.
        private static bool PrimaryButtonDown => (System.Windows.Forms.Control.MouseButtons & System.Windows.Forms.MouseButtons.Left) != 0;

        private void Taskbar_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (IsLocked || !PrimaryButtonDown)
            {
                return;
            }

            // A click on a control (a button, the clock, the tray, the language) is a click, not a drag of the panel: only the
            // background of the panel, and the strip along its edge, start one.
            bool resize = IsMouseInResizeArea();
            if (!resize && e.OriginalSource is DependencyObject source && IsOnControl(source))
            {
                return;
            }

            // Start low-level mouse hook to receive current drag position
            // The hook should be stopped upon mouse up
            StartMouseDragHook(resize);
        }

        private bool IsOnControl(DependencyObject source)
        {
            for (DependencyObject node = source; node != null && !ReferenceEquals(node, this); node = node is System.Windows.Media.Visual || node is System.Windows.Media.Media3D.Visual3D
                     ? System.Windows.Media.VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node))
            {
                if (node is System.Windows.Controls.Primitives.ButtonBase || node is GroupBox || node is System.Windows.Controls.Primitives.Thumb ||
                    node is UltraWinBar.Controls.InputLanguage)
                {
                    return true;
                }
            }

            return false;
        }

        private AppBarEdge DragCoordsToScreenEdge(int x, int y)
        {
            // The areas of the screen which determine the dragged-to edge are divided in an X.
            // To determine the edge, split the screen into quadrants, and then split the quadrants diagonally, alternating.
            double relativeX = ((double)x - Screen.Bounds.Left) / Screen.Bounds.Width;
            double relativeY = ((double)y - Screen.Bounds.Top) / Screen.Bounds.Height;

            // We will use the relative coordinates to form quadrants
            // Determine the edge based on the quadrant

            if (relativeX < 0.5 && relativeY < 0.5)
            {
                // top-left quadrant
                if (relativeX >= relativeY)
                {
                    return AppBarEdge.Top;
                }
                else
                {
                    return AppBarEdge.Left;
                }
            }
            else if (relativeX >= 0.5 && relativeY < 0.5)
            {
                // top-right quadrant
                // adjust relativeX to the same base as relativeY
                relativeX -= 0.5;

                if (relativeX + relativeY < 0.5)
                {
                    return AppBarEdge.Top;
                }
                else
                {
                    return AppBarEdge.Right;
                }
            }
            else if (relativeX < 0.5 && relativeY >= 0.5)
            {
                // bottom-left quadrant
                // adjust relativeY to the same base as relativeX
                relativeY -= 0.5;

                if (relativeX + relativeY < 0.5)
                {
                    return AppBarEdge.Left;
                }
                else
                {
                    return AppBarEdge.Bottom;
                }
            }
            else
            {
                // bottom-right quadrant
                if (relativeX >= relativeY)
                {
                    return AppBarEdge.Right;
                }
                else
                {
                    return AppBarEdge.Bottom;
                }
            }
        }

        private void MouseDragHook_LowLevelMouseEvent(object sender, LowLevelMouseHook.LowLevelMouseEventArgs e)
        {
            switch (e.Message)
            {
                case NativeMethods.WM.MOUSEMOVE:
                    if (_mouseDragStart == null)
                    {
                        return;
                    }

                    // The release was missed (or never seen): the drag is over, and a pointer moving over the panel does nothing.
                    if (!PrimaryButtonDown)
                    {
                        StopMouseDragHook();
                        return;
                    }

                    if (_mouseDragResize)
                    {
                        // Coalesced: only the latest pointer position is applied, once per frame after rendering,
                        // so a burst of moves never queues a backlog of one-row steps behind the pointer.
                        _resizePoint = e.HookStruct.pt;
                        if (!_resizePending)
                        {
                            _resizePending = true;
                            Dispatcher.BeginInvoke(new Action(ApplyResizePoint), System.Windows.Threading.DispatcherPriority.Input);
                        }
                        return;
                    }

                    if (Math.Abs(e.HookStruct.pt.X - (double)(_mouseDragStart?.X)) <= SystemParameters.MinimumHorizontalDragDistance ||
                        Math.Abs(e.HookStruct.pt.Y - (double)(_mouseDragStart?.Y)) <= SystemParameters.MinimumVerticalDragDistance)
                    {
                        return;
                    }

                    AppBarEdge newEdge = DragCoordsToScreenEdge(e.HookStruct.pt.X, e.HookStruct.pt.Y);
                    if (newEdge != AppBarEdge)
                    {
                        // MoveToEdge writes Settings and can reopen taskbars: never run it on the hook
                        // thread (review Н14). Capture the edge; a queued reopen must not race a later
                        // drag update still reading a stale AppBarEdge off the hook thread.
                        Dispatcher.BeginInvoke(() => MoveToEdge(newEdge));
                    }
                    break;
                case NativeMethods.WM.LBUTTONUP:
                case NativeMethods.WM.LBUTTONDOWN:
                case NativeMethods.WM.MBUTTONUP:
                case NativeMethods.WM.MBUTTONDOWN:
                case NativeMethods.WM.RBUTTONUP:
                case NativeMethods.WM.RBUTTONDOWN:
                case NativeMethods.WM.XBUTTONUP:
                case NativeMethods.WM.XBUTTONDOWN:
                    StopMouseDragHook();
                    break;
            }
        }

        /// <summary>
        /// Moves this taskbar to another edge, updating whichever setting owns this
        /// taskbar's edge. Edges already occupied by another taskbar are rejected.
        /// </summary>
        private void MoveToEdge(AppBarEdge newEdge)
        {
            if (Settings.Instance.EnabledEdges.Contains(newEdge))
            {
                return;
            }

            if (IsPrimaryEdge)
            {
                Settings.Instance.Edge = newEdge;
                return;
            }

            var edges = new System.Collections.Generic.List<AppBarEdge>(Settings.Instance.AdditionalEdges);
            int index = edges.IndexOf(AppBarEdge);

            if (index >= 0)
            {
                edges[index] = newEdge;
            }
            else
            {
                edges.Add(newEdge);
            }

            // Assigning a new list instance notifies WindowManager, which reopens the taskbars.
            Settings.Instance.AdditionalEdges = edges;
        }

        private LowLevelMouseHook.POINT _resizePoint;
        private bool _resizePending;

        // Jumps straight to the size whose edge is nearest the pointer, instead of one row per event.
        private void ApplyResizePoint()
        {
            _resizePending = false;
            if (!_mouseDragResize) return;
            if (!PrimaryButtonDown)
            {
                StopMouseDragHook();
                return;
            }

            bool vertical = Orientation == Orientation.Vertical;
            double distance = AppBarEdge switch
            {
                AppBarEdge.Left => _resizePoint.X - Screen.Bounds.Left,
                AppBarEdge.Right => Screen.Bounds.Right - _resizePoint.X,
                AppBarEdge.Top => _resizePoint.Y - Screen.Bounds.Top,
                _ => Screen.Bounds.Bottom - _resizePoint.Y
            };
            double baseDip = Settings.Instance.TaskbarScale *
                (Application.Current.FindResource(vertical ? "TaskbarWidth" : "TaskbarHeight") as double? ?? 0);
            int count = PanelLayout.SizeCountForDistance(distance, DpiScale, baseDip, DesiredRowHeight, _unlockedMargin,
                vertical ? Settings.Instance.TaskbarWidthLimit : Settings.Instance.RowLimit);
            if (vertical) { if (TaskbarWidthCount != count) TaskbarWidthCount = count; }
            else if (Rows != count) Rows = count;
        }

        private void StartMouseDragHook(bool resize)
        {
            if (_mouseDragHookSubscription != null || !PrimaryButtonDown)
            {
                return;
            }

            // R9-L: shared dedicated hook thread instead of installing a hook on the UI thread
            // (review Н14) for the lifetime of this drag.
            try
            {
                _mouseDragHookSubscription = InputHookHost.SubscribeMouse("Taskbar panel drag", MouseDragHook_LowLevelMouseEvent);
            }
            catch (Exception error)
            {
                ShellLogger.Warning($"Mouse drag hook could not be initialized: {error.Message}");
                StopMouseDragHook();
                return;
            }
            // The first hook takes a thread and some milliseconds: the button may have been let go meanwhile, and that release is gone.
            if (!PrimaryButtonDown)
            {
                StopMouseDragHook();
                return;
            }

            _mouseDragStart = new Point(System.Windows.Forms.Cursor.Position.X, System.Windows.Forms.Cursor.Position.Y);
            _mouseDragResize = resize;

            ShellLogger.Debug($"Mouse drag hook started");
        }

        private void StopMouseDragHook()
        {
            if (_mouseDragHookSubscription == null)
            {
                return;
            }

            _mouseDragHookSubscription.Dispose();
            _mouseDragHookSubscription = null;
            _mouseDragStart = null;
            _mouseDragResize = false;

            ShellLogger.Debug("Mouse drag hook removed");
        }

        private bool IsMouseInResizeArea()
        {
            if (IsLocked || Handle == IntPtr.Zero || !NativeMethods.GetWindowRect(Handle, out NativeMethods.Rect bounds)) return false;

            // The window's rectangle as the system has it, in pixels, like the pointer: the Left, Top and Width of the window are in
            // device-independent units, and early after the start they are not yet where the panel is.
            int strip = (int)Math.Ceiling((_unlockedMargin > 0 ? _unlockedMargin : SystemParameters.MinimumVerticalDragDistance * Settings.Instance.TaskbarScale) * DpiScale);
            return PanelLayout.InResizeStrip(AppBarEdge, bounds, System.Windows.Forms.Cursor.Position.X, System.Windows.Forms.Cursor.Position.Y, strip);
        }

        private void Taskbar_MouseMove(object sender, MouseEventArgs e)
        {
            // Show resize cursor for resizable taskbars
            if (IsMouseInResizeArea() || _mouseDragResize)
            {
                Cursor = Orientation == Orientation.Horizontal ? Cursors.SizeNS : Cursors.SizeWE;
            }
            else
            {
                Cursor = Cursors.Arrow;
            }
        }
        #endregion
    }
}
