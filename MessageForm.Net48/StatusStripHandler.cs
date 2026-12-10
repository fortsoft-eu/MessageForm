/**
 * This is open-source software licensed under the terms of the MIT License.
 *
 * Copyright (c) 2022-2026 Petr Červinka - FortSoft <cervinka@fortsoft.eu>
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
 * Last modified for version 1.1.1.1
 */

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace FortSoft.Controls {

    /// <summary>
    /// Manages status messages, their priorities, and the optional keyboard indicators.
    /// </summary>
    public sealed class StatusStripHandler : Component {

        /// <summary>
        /// Draws the status message with an ellipsis when its label is too narrow.
        /// </summary>
        private sealed class StatusStripRenderer : ToolStripSystemRenderer {

            /// <summary>
            /// Status label that displays messages in the left field.
            /// </summary>
            private readonly ToolStripStatusLabel messageLabel;

            /// <summary>
            /// Creates the renderer for the status message label.
            /// </summary>
            internal StatusStripRenderer(ToolStripStatusLabel messageLabel) {
                this.messageLabel = messageLabel;
            }

            /// <summary>
            /// Applies ellipsis rendering to the status message while preserving other item rendering.
            /// </summary>
            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e) {
                if (e.Item == messageLabel) {
                    e.TextFormat |= TextFormatFlags.EndEllipsis;
                }
                base.OnRenderItemText(e);
            }
        }

        /// <summary>
        /// Identifies the lifetime and priority of a message in the left status field.
        /// </summary>
        public enum StatusMessageType {

            /// <summary>
            /// Clears the current status messages.
            /// </summary>
            Empty,

            /// <summary>
            /// Shows a message for the configured interval.
            /// </summary>
            Temporary,

            /// <summary>
            /// Stores a lower-priority message until it is cleared.
            /// </summary>
            PersistentB,

            /// <summary>
            /// Stores a higher-priority persistent message until it is cleared.
            /// </summary>
            PersistentA
        }

        /// <summary>
        /// Holds the messages and expiration state for one status context.
        /// </summary>
        private sealed class MessageState {

            /// <summary>
            /// Stored message with the higher persistent priority.
            /// </summary>
            internal string PersistentA;

            /// <summary>
            /// Stored message used when no higher-priority persistent message is active.
            /// </summary>
            internal string PersistentB;

            /// <summary>
            /// Current short-lived message for this context.
            /// </summary>
            internal string Temporary;

            /// <summary>
            /// Deadline for the temporary message, measured on the monotonic timer.
            /// </summary>
            internal long ExpiresAt;

            /// <summary>
            /// Indicates whether the ready message is shown when other messages are cleared.
            /// </summary>
            internal bool Ready;
        }

        /// <summary>
        /// Display order of the supported lock-key indicators.
        /// </summary>
        private static readonly Keys[] indicatorOrder = {
            Keys.CapsLock,
            Keys.NumLock,
            Keys.Insert,
            Keys.Scroll
        };

        /// <summary>
        /// Associates a status label with the text shown for a locked or unlocked key.
        /// </summary>
        private sealed class KeyIndicator {

            /// <summary>
            /// Status item associated with a keyboard indicator.
            /// </summary>
            internal ToolStripStatusLabel Label;

            /// <summary>
            /// Caption displayed when the corresponding key is locked.
            /// </summary>
            internal string ActiveCaption;

            /// <summary>
            /// Caption displayed when the corresponding key is unlocked.
            /// </summary>
            internal string InactiveCaption;
        }

        /// <summary>
        /// Status strip managed by this handler.
        /// </summary>
        private readonly StatusStrip statusStrip;

        /// <summary>
        /// Status label that displays messages in the left field.
        /// </summary>
        private readonly ToolStripStatusLabel messageLabel;

        /// <summary>
        /// Tooltip shown when the status message is too long to display in full.
        /// </summary>
        private readonly ToolTip toolTip;

        /// <summary>
        /// Native context menu used by the status strip.
        /// </summary>
        private readonly System.Windows.Forms.ContextMenu contextMenu;

        /// <summary>
        /// Managed context menu used by the status strip.
        /// </summary>
        private readonly ContextMenuStrip contextMenuStrip;

        /// <summary>
        /// Mapping from lock keys to their labels and captions.
        /// </summary>
        private readonly Dictionary<Keys, KeyIndicator> indicators = new Dictionary<Keys, KeyIndicator>();

        /// <summary>
        /// Saved message states keyed by their associated contexts.
        /// </summary>
        private readonly Dictionary<object, MessageState> messages = new Dictionary<object, MessageState>();

        /// <summary>
        /// Monotonic clock used to track temporary message deadlines.
        /// </summary>
        private readonly Stopwatch messageClock = Stopwatch.StartNew();

        /// <summary>
        /// Timer used to expire the temporary status message.
        /// </summary>
        private readonly System.Windows.Forms.Timer labelTimer;

        /// <summary>
        /// Maximum lifetime in milliseconds of a temporary message.
        /// </summary>
        private readonly int temporaryMessageInterval;

        /// <summary>
        /// Text displayed after a temporary message expires without a replacement.
        /// </summary>
        private readonly string readyMessage;

        /// <summary>
        /// Context whose messages are currently displayed.
        /// </summary>
        private object messageContext;

        /// <summary>
        /// Status item currently under the mouse pointer.
        /// </summary>
        private ToolStripItem hoveredItem;

        /// <summary>
        /// Unwrapped text of the message currently displayed.
        /// </summary>
        private string message = string.Empty;

        /// <summary>
        /// Alternate status text used when the current context has no message.
        /// </summary>
        private string fallbackMessage;

        /// <summary>
        /// Message text captured when the context menu opened.
        /// </summary>
        private string copyMessage = string.Empty;

        /// <summary>
        /// Track whether the copy menu is open and whether the handler has been disposed.
        /// </summary>
        private bool menuOpen, disposed;

        /// <summary>
        /// Occurs when a status strip operation fails.
        /// </summary>
        public event EventHandler<ThreadExceptionEventArgs> Error;

        /// <summary>
        /// Occurs when the displayed message changes.
        /// </summary>
        public event EventHandler MessageChanged;

        /// <summary>
        /// Connects a message label to the status strip and initializes the requested presentation.
        /// </summary>
        public StatusStripHandler(StatusStrip statusStrip, ToolStripStatusLabel messageLabel,
                bool useContextMenuStrip = false, string copyCaption = "&Copy",
                string readyMessage = "Ready.", int temporaryMessageInterval = 30000,
                bool useDefaultPresentation = true) {
            if (statusStrip == null) {
                throw new ArgumentNullException(nameof(statusStrip));
            }
            if (messageLabel == null) {
                throw new ArgumentNullException(nameof(messageLabel));
            }
            this.statusStrip = statusStrip;
            this.messageLabel = messageLabel;
            if (messageLabel.Owner != statusStrip) {
                throw new ArgumentException("The message label must belong to the status strip.",
                    nameof(messageLabel));
            }
            if (temporaryMessageInterval <= 0) {
                throw new ArgumentOutOfRangeException(nameof(temporaryMessageInterval));
            }
            this.temporaryMessageInterval = temporaryMessageInterval;
            this.readyMessage = readyMessage ?? string.Empty;
            messageContext = statusStrip;
            labelTimer = new System.Windows.Forms.Timer {
                Interval = temporaryMessageInterval
            };
            labelTimer.Tick += new EventHandler(OnMessageExpired);
            if (useDefaultPresentation) {
                toolTip = new ToolTip {
                    ShowAlways = true,
                    UseAnimation = false,
                    UseFading = false
                };
                messageLabel.AutoSize = false;
                messageLabel.Spring = true;
                statusStrip.LayoutStyle = ToolStripLayoutStyle.Table;
                statusStrip.MaximumSize = new Size(0, 20);
                statusStrip.MinimumSize = new Size(0, 20);
                statusStrip.Renderer = new StatusStripRenderer(messageLabel);
                statusStrip.ShowItemToolTips = false;
                statusStrip.Paint += new PaintEventHandler(OnPaint);
                statusStrip.LayoutCompleted += new EventHandler(OnLayoutCompleted);
                statusStrip.MouseDown += new MouseEventHandler(OnMouseActivity);
                statusStrip.MouseUp += new MouseEventHandler(OnMouseActivity);
                statusStrip.MouseMove += new MouseEventHandler(OnMouseActivity);
                statusStrip.MouseLeave += new EventHandler(OnMouseLeave);
                statusStrip.ItemAdded += new ToolStripItemEventHandler(OnItemAdded);
                statusStrip.ItemRemoved += new ToolStripItemEventHandler(OnItemRemoved);
                foreach (ToolStripItem item in statusStrip.Items) {
                    AttachItemMouseEvents(item);
                }
                messageLabel.MouseEnter += new EventHandler(OnMessageMouseEnter);
                messageLabel.MouseLeave += new EventHandler(OnMouseLeave);
                if (useContextMenuStrip) {
                    contextMenuStrip = new ContextMenuStrip();
                    contextMenuStrip.Items.Add(copyCaption, null, OnCopy);
                    contextMenuStrip.Opening += new CancelEventHandler(OnContextMenuStripOpening);
                    contextMenuStrip.Closed += new ToolStripDropDownClosedEventHandler(OnContextMenuClosed);
                } else {
                    contextMenu = new System.Windows.Forms.ContextMenu();
                    contextMenu.MenuItems.Add(new MenuItem(copyCaption, new EventHandler(OnCopy)));
                    contextMenu.Popup += new EventHandler(OnContextMenuPopup);
                    contextMenu.Collapse += new EventHandler(OnContextMenuClosed);
                }
                statusStrip.ContextMenu = null;
                statusStrip.ContextMenuStrip = null;
            }
            statusStrip.Disposed += new EventHandler(OnStatusStripDisposed);
            Message = messageLabel.Text;
        }

        /// <summary>
        /// Gets the status strip so callers can place additional items.
        /// </summary>
        public StatusStrip StatusStrip {
            get {
                return statusStrip;
            }
        }

        /// <summary>
        /// Gets the displayed message or replaces the active context's stored messages.
        /// </summary>
        public string Message {
            get {
                return message;
            }
            set {
                SetMessageCore(messageContext, StatusMessageType.PersistentB, value, true);
            }
        }

        /// <summary>
        /// Gets or sets the message shown when the active context has no pending or persistent message.
        /// </summary>
        public string FallbackMessage {
            get {
                return fallbackMessage;
            }
            set {
                if (disposed || statusStrip.IsDisposed) {
                    return;
                }
                if (statusStrip.InvokeRequired) {
                    statusStrip.Invoke(new MethodInvoker(() => FallbackMessage = value));
                    return;
                }
                fallbackMessage = IsNullOrWhiteSpace(value) ? null : value;
                UpdateMessages();
            }
        }

        /// <summary>
        /// Gets or sets the context whose messages are displayed.
        /// </summary>
        public object MessageContext {
            get {
                return messageContext;
            }
            set {
                if (disposed || statusStrip.IsDisposed) {
                    return;
                }
                if (statusStrip.InvokeRequired) {
                    statusStrip.Invoke(new MethodInvoker(() => MessageContext = value));
                    return;
                }
                messageContext = value ?? statusStrip;
                GetMessageState(messageContext);
                UpdateMessages();
            }
        }

        /// <summary>
        /// Clears all status messages in the active context.
        /// </summary>
        public void SetMessage() => SetMessage(StatusMessageType.Empty);

        /// <summary>
        /// Updates or clears a status message at the specified priority.
        /// </summary>
        /// <param name="statusMessageType">Priority and lifetime of the message.</param>
        /// <param name="text">Status text, or an empty value to clear the specified level.</param>
        public void SetMessage(StatusMessageType statusMessageType, string text = null) {
            SetMessage(messageContext, statusMessageType, text);
        }

        /// <summary>
        /// Updates or clears a status message at the specified priority.
        /// </summary>
        /// <param name="context">Context that owns the message.</param>
        /// <param name="statusMessageType">Priority and lifetime of the message.</param>
        /// <param name="text">Status text, or an empty value to clear the specified level.</param>
        public void SetMessage(object context, StatusMessageType statusMessageType, string text) {
            SetMessageCore(context ?? messageContext, statusMessageType, text, false);
        }

        /// <summary>
        /// Updates the chosen context on the UI thread and recalculates the display.
        /// </summary>
        private void SetMessageCore(object context, StatusMessageType statusMessageType, string text,
                bool replace) {
            if (disposed || statusStrip.IsDisposed) {
                return;
            }
            if (statusStrip.InvokeRequired) {
                MethodInvoker update = new MethodInvoker(
                    () => SetMessageCore(context, statusMessageType, text, replace));
                statusStrip.Invoke(update);
                return;
            }
            MessageState state = GetMessageState(context);
            if (replace) {
                state.PersistentA = null;
                state.PersistentB = null;
                state.Temporary = null;
                state.Ready = false;
            }
            string value = IsNullOrWhiteSpace(text) && !replace ? null : text;
            switch (statusMessageType) {
                case StatusMessageType.Temporary:
                    state.Temporary = value;
                    state.ExpiresAt = messageClock.ElapsedMilliseconds + temporaryMessageInterval;
                    state.Ready = true;
                    break;
                case StatusMessageType.PersistentB:
                    state.PersistentB = value;
                    if (value != null && state.PersistentA == null) {
                        state.Temporary = null;
                        state.Ready = false;
                    }
                    break;
                case StatusMessageType.PersistentA:
                    state.PersistentA = value;
                    if (value != null) {
                        state.Temporary = null;
                        state.Ready = false;
                    }
                    break;
                default:
                    state.PersistentA = null;
                    state.PersistentB = null;
                    state.Temporary = null;
                    state.Ready = false;
                    break;
            }
            UpdateMessages();
        }

        /// <summary>
        /// Reports whether a string lacks any non-whitespace characters.
        /// </summary>
        private static bool IsNullOrWhiteSpace(string text) {
            if (text == null) {
                return true;
            }
            foreach (char character in text) {
                if (!char.IsWhiteSpace(character)) {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Gets or creates the state associated with a status context.
        /// </summary>
        private MessageState GetMessageState(object context) {
            MessageState state;
            if (!messages.TryGetValue(context, out state)) {
                state = new MessageState();
                messages.Add(context, state);
            }
            return state;
        }

        /// <summary>
        /// Refreshes the display after a timed message reaches its deadline.
        /// </summary>
        private void OnMessageExpired(object sender, EventArgs e) {
            labelTimer.Stop();
            UpdateMessages();
        }

        /// <summary>
        /// Expires temporary messages, updates the visible text, and schedules the next deadline.
        /// </summary>
        private void UpdateMessages() {
            labelTimer.Stop();
            long now = messageClock.ElapsedMilliseconds;
            long next = long.MaxValue;
            foreach (MessageState state in messages.Values) {
                if (state.Temporary == null) {
                    continue;
                }
                if (state.ExpiresAt <= now) {
                    state.Temporary = null;
                } else if (state.ExpiresAt < next) {
                    next = state.ExpiresAt;
                }
            }
            MessageState current = GetMessageState(messageContext);
            string text = current.Temporary ?? current.PersistentA ?? current.PersistentB ?? fallbackMessage;
            if (text == null) {
                text = current.Ready ? readyMessage : string.Empty;
            }
            if (next != long.MaxValue) {
                labelTimer.Interval = (int)Math.Max(1, next - messageClock.ElapsedMilliseconds);
                labelTimer.Start();
            }
            if (message != text) {
                message = text;
                messageLabel.Text = text.Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ').Trim();
                UpdateHoverState();
                MessageChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Gets whether the full message exceeds the width of its displayed label.
        /// </summary>
        public bool IsMessageClipped {
            get {
                return messageLabel.GetPreferredSize(Size.Empty).Width > messageLabel.Width;
            }
        }

        /// <summary>
        /// Associates a supported keyboard state with a label and orders the registered indicators.
        /// </summary>
        /// <param name="key">Caps Lock, Num Lock, Insert, or Scroll Lock.</param>
        /// <param name="label">Status label already owned by the strip.</param>
        /// <param name="activeCaption">Text shown when the key is locked.</param>
        /// <param name="inactiveCaption">Text shown when the key is unlocked.</param>
        public void RegisterKeyIndicator(Keys key, ToolStripStatusLabel label, string activeCaption,
                string inactiveCaption = "") {
            if (Array.IndexOf(indicatorOrder, key) < 0) {
                throw new ArgumentException("Only Caps Lock, Num Lock, Insert and Scroll Lock are supported.",
                    nameof(key));
            }
            if (label == null || label.Owner != statusStrip || label == messageLabel) {
                throw new ArgumentException("The indicator must be a separate label in this status strip.",
                    nameof(label));
            }
            foreach (KeyValuePair<Keys, KeyIndicator> existing in indicators) {
                if (existing.Key != key && existing.Value.Label == label) {
                    throw new ArgumentException("The label already displays another key.", nameof(label));
                }
            }
            indicators[key] = new KeyIndicator {
                Label = label,
                ActiveCaption = activeCaption ?? string.Empty,
                InactiveCaption = inactiveCaption ?? string.Empty
            };
            statusStrip.SuspendLayout();
            try {
                foreach (Keys ordered in indicatorOrder) {
                    KeyIndicator indicator;
                    if (indicators.TryGetValue(ordered, out indicator)) {
                        statusStrip.Items.Remove(indicator.Label);
                        statusStrip.Items.Add(indicator.Label);
                    }
                }
                UpdateKeyIndicators();
            } finally {
                statusStrip.ResumeLayout();
            }
        }

        /// <summary>
        /// Reports whether the label for the requested key is available to display.
        /// </summary>
        public bool IsKeyIndicatorVisible(Keys key) {
            return indicators[key].Label.Available;
        }

        /// <summary>
        /// Shows or hides the label for the specified key.
        /// </summary>
        public void SetKeyIndicatorVisible(Keys key, bool visible) {
            indicators[key].Label.Available = visible;
            UpdateKeyIndicators();
        }

        /// <summary>
        /// Refreshes the captions from the current lock-key states.
        /// </summary>
        public void UpdateKeyIndicators() {
            foreach (KeyValuePair<Keys, KeyIndicator> entry in indicators) {
                KeyIndicator indicator = entry.Value;
                if (!indicator.Label.Available) {
                    continue;
                }
                string text;
                if (Control.IsKeyLocked(entry.Key)) {
                    text = indicator.ActiveCaption;
                } else {
                    text = indicator.InactiveCaption;
                }
                if (indicator.Label.Text != text) {
                    indicator.Label.Text = text;
                }
            }
        }

        /// <summary>
        /// Draws the border line along the top of the status strip.
        /// </summary>
        private void OnPaint(object sender, PaintEventArgs e) {
            e.Graphics.DrawLine(SystemPens.Control,
                e.ClipRectangle.X,
                e.ClipRectangle.Y,
                e.ClipRectangle.X + e.ClipRectangle.Width,
                e.ClipRectangle.Y);
        }

        /// <summary>
        /// Recalculates the message tooltip and menu after layout changes.
        /// </summary>
        private void OnLayoutCompleted(object sender, EventArgs e) {
            UpdateHoverState();
        }

        /// <summary>
        /// Subscribes to mouse activity on a status strip item.
        /// </summary>
        private void AttachItemMouseEvents(ToolStripItem item) {
            item.MouseDown += new MouseEventHandler(OnMouseActivity);
            item.MouseUp += new MouseEventHandler(OnMouseActivity);
            item.MouseMove += new MouseEventHandler(OnMouseActivity);
        }

        /// <summary>
        /// Unsubscribes from mouse activity on a status strip item.
        /// </summary>
        private void DetachItemMouseEvents(ToolStripItem item) {
            item.MouseDown -= new MouseEventHandler(OnMouseActivity);
            item.MouseUp -= new MouseEventHandler(OnMouseActivity);
            item.MouseMove -= new MouseEventHandler(OnMouseActivity);
        }

        /// <summary>
        /// Starts tracking mouse activity for a newly added item.
        /// </summary>
        private void OnItemAdded(object sender, ToolStripItemEventArgs e) {
            AttachItemMouseEvents(e.Item);
        }

        /// <summary>
        /// Stops tracking mouse activity for the removed item.
        /// </summary>
        private void OnItemRemoved(object sender, ToolStripItemEventArgs e) {
            DetachItemMouseEvents(e.Item);
        }

        /// <summary>
        /// Updates the current mouse target and its tooltip or menu.
        /// </summary>
        private void OnMouseActivity(object sender, MouseEventArgs e) {
            ToolStripItem item = sender as ToolStripItem ?? statusStrip.GetItemAt(e.Location);
            if (item != hoveredItem) {
                hoveredItem = item;
                UpdateHoverState();
            }
        }

        /// <summary>
        /// Shows available message actions when the pointer enters the message label.
        /// </summary>
        private void OnMessageMouseEnter(object sender, EventArgs e) {
            hoveredItem = messageLabel;
            UpdateHoverState();
        }

        /// <summary>
        /// Clears the hovered item and its associated tooltip or menu.
        /// </summary>
        private void OnMouseLeave(object sender, EventArgs e) {
            hoveredItem = null;
            UpdateHoverState();
        }

        /// <summary>
        /// Shows copy actions and a tooltip when the hovered item and available text allow them.
        /// </summary>
        private void UpdateHoverState() {
            if (disposed || toolTip == null) {
                return;
            }
            bool canCopy = hoveredItem == messageLabel && !IsNullOrWhiteSpace(message);
            statusStrip.ContextMenu = canCopy ? contextMenu : null;
            statusStrip.ContextMenuStrip = canCopy ? contextMenuStrip : null;
            string text;
            if (hoveredItem == messageLabel && !menuOpen && IsMessageClipped) {
                text = message;
            } else {
                text = string.Empty;
            }
            if (toolTip.GetToolTip(statusStrip) != text) {
                toolTip.SetToolTip(statusStrip, text);
            }
        }

        /// <summary>
        /// Captures the full original message before a copy menu opens.
        /// </summary>
        private void PrepareCopy() {
            copyMessage = message;
            menuOpen = true;
            UpdateHoverState();
        }

        /// <summary>
        /// Prepares the original message and enables the native Copy item when appropriate.
        /// </summary>
        private void OnContextMenuPopup(object sender, EventArgs e) {
            PrepareCopy();
            contextMenu.MenuItems[0].Enabled = copyMessage.Length > 0;
        }

        /// <summary>
        /// Prepares the original message and enables the managed Copy item when appropriate.
        /// </summary>
        private void OnContextMenuStripOpening(object sender, CancelEventArgs e) {
            PrepareCopy();
            contextMenuStrip.Items[0].Enabled = copyMessage.Length > 0;
        }

        /// <summary>
        /// Restores tooltip behavior after the copy menu closes.
        /// </summary>
        private void OnContextMenuClosed(object sender, EventArgs e) {
            menuOpen = false;
            UpdateHoverState();
        }

        /// <summary>
        /// Copies the message captured when the menu opened.
        /// </summary>
        private void OnCopy(object sender, EventArgs e) {
            if (copyMessage.Length == 0) {
                return;
            }
            try {
                Clipboard.SetText(copyMessage);
            } catch (Exception exception) {
                Trace.TraceError("Status message copy failed: {0}", exception);
                Error?.Invoke(this, new ThreadExceptionEventArgs(exception));
            }
        }

        /// <summary>
        /// Releases the handler when the associated status strip is disposed.
        /// </summary>
        private void OnStatusStripDisposed(object sender, EventArgs e) {
            Dispose();
        }

        /// <summary>
        /// Stops timers and releases event subscriptions, menus, and other resources owned by the handler.
        /// </summary>
        protected override void Dispose(bool disposing) {
            if (disposing && !disposed) {
                disposed = true;
                labelTimer.Stop();
                labelTimer.Tick -= new EventHandler(OnMessageExpired);
                labelTimer.Dispose();
                messages.Clear();
                statusStrip.Disposed -= new EventHandler(OnStatusStripDisposed);
                if (toolTip != null) {
                    statusStrip.Paint -= new PaintEventHandler(OnPaint);
                    statusStrip.LayoutCompleted -= new EventHandler(OnLayoutCompleted);
                    statusStrip.MouseDown -= new MouseEventHandler(OnMouseActivity);
                    statusStrip.MouseUp -= new MouseEventHandler(OnMouseActivity);
                    statusStrip.MouseMove -= new MouseEventHandler(OnMouseActivity);
                    statusStrip.MouseLeave -= new EventHandler(OnMouseLeave);
                    statusStrip.ItemAdded -= new ToolStripItemEventHandler(OnItemAdded);
                    statusStrip.ItemRemoved -= new ToolStripItemEventHandler(OnItemRemoved);
                    foreach (ToolStripItem item in statusStrip.Items) {
                        DetachItemMouseEvents(item);
                    }
                    messageLabel.MouseEnter -= new EventHandler(OnMessageMouseEnter);
                    messageLabel.MouseLeave -= new EventHandler(OnMouseLeave);
                    if (contextMenu != null) {
                        if (statusStrip.ContextMenu == contextMenu) {
                            statusStrip.ContextMenu = null;
                        }
                        contextMenu.Dispose();
                    }
                    if (contextMenuStrip != null) {
                        if (statusStrip.ContextMenuStrip == contextMenuStrip) {
                            statusStrip.ContextMenuStrip = null;
                        }
                        contextMenuStrip.Dispose();
                    }
                    toolTip.Dispose();
                }
            }
            base.Dispose(disposing);
        }
    }
}
