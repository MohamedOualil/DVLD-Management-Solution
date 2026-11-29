#nullable enable
using Guna.UI2.WinForms;
using System;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Helpers
{
    /// <summary>
    /// Attaches a debounced search timer and Enter/Escape keyboard shortcuts to a search textbox.
    /// </summary>
    public sealed class SearchDebounceHelper : IDisposable
    {
        private readonly Guna2TextBox _textBox;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly Action _onSearchTriggered;
        private readonly Func<bool>? _shouldSuppress;

        private SearchDebounceHelper(
            Guna2TextBox textBox,
            Action onSearchTriggered,
            int intervalMs,
            Func<bool>? shouldSuppress)
        {
            _textBox = textBox ?? throw new ArgumentNullException(nameof(textBox));
            _onSearchTriggered = onSearchTriggered ?? throw new ArgumentNullException(nameof(onSearchTriggered));
            _shouldSuppress = shouldSuppress;

            _timer = new System.Windows.Forms.Timer { Interval = intervalMs };
            _timer.Tick += OnTimerTick;
            _textBox.TextChanged += OnTextChanged;
            _textBox.KeyDown += OnKeyDown;
        }

        public static SearchDebounceHelper Attach(
            Guna2TextBox textBox,
            Action onSearchTriggered,
            int intervalMs = 300,
            Func<bool>? shouldSuppress = null)
        {
            return new SearchDebounceHelper(textBox, onSearchTriggered, intervalMs, shouldSuppress);
        }

        public void CancelPending() => _timer.Stop();

        private void OnTimerTick(object? sender, EventArgs e)
        {
            _timer.Stop();
            if (_shouldSuppress?.Invoke() != true)
                _onSearchTriggered();
        }

        private void OnTextChanged(object? sender, EventArgs e)
        {
            _timer.Stop();
            if (_shouldSuppress?.Invoke() == true)
                return;

            if (string.IsNullOrEmpty(_textBox.Text))
                _onSearchTriggered();
            else
                _timer.Start();
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                _timer.Stop();
                if (_shouldSuppress?.Invoke() != true)
                    _onSearchTriggered();
            }
            else if (e.KeyCode == Keys.Escape && _textBox.TextLength > 0)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                _timer.Stop();
                _textBox.Clear();
            }
        }

        public void Dispose()
        {
            _timer.Stop();
            _timer.Tick -= OnTimerTick;
            _textBox.TextChanged -= OnTextChanged;
            _textBox.KeyDown -= OnKeyDown;
            _timer.Dispose();
        }
    }
}
