using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace MyWinFormsDemo
{
    public partial class FirstTabView : UserControl
    {
        private const int MaxDigits = 10;
        private string _digits = string.Empty;

        public FirstTabView()
        {
            InitializeComponent();
            BindKeypadEvents();
            ResetInput();
        }

        public bool HandleKeyboardInput(Keys key)
        {
            int keyValue = (int)key;

            if (keyValue >= (int)Keys.D0 && keyValue <= (int)Keys.D9)
            {
                AppendDigit((keyValue - (int)Keys.D0).ToString());
                return true;
            }

            if (keyValue >= (int)Keys.NumPad0 && keyValue <= (int)Keys.NumPad9)
            {
                AppendDigit((keyValue - (int)Keys.NumPad0).ToString());
                return true;
            }

            switch (key)
            {
                case Keys.Back:
                    RemoveLastDigit();
                    return true;
                case Keys.Enter:
                    SubmitNumber();
                    return true;
                case Keys.Escape:
                    ResetInput();
                    return true;
            }

            return false;
        }

        private void BindKeypadEvents()
        {
            //保留按鈕
            foreach (var btn in GetAllControls(this).OfType<Button>())
            {
                string text = btn.Text.Trim();

                if (text.Length == 1 && char.IsDigit(text[0]))
                {
                    btn.Click += (_, _) => AppendDigit(text);
                }
                else if (text.Equals("Back", StringComparison.OrdinalIgnoreCase))
                {
                    btn.Click += (_, _) => RemoveLastDigit();
                }
                else if (text.Equals("Enter", StringComparison.OrdinalIgnoreCase))
                {
                    btn.Click += (_, _) => SubmitNumber();
                }
                else if (text.Equals("Clear", StringComparison.OrdinalIgnoreCase))
                {
                    btn.Click += (_, _) => ResetInput();
                }
            }
        }

        private static IEnumerable<Control> GetAllControls(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                yield return child;
                foreach (var descendant in GetAllControls(child))
                {
                    yield return descendant;
                }
            }
        }

        private void AppendDigit(string digit)
        {
            if (_digits.Length >= MaxDigits)
                return;

            _digits += digit;
            UpdateDisplay();
        }

        private void RemoveLastDigit()
        {
            if (_digits.Length == 0)
                return;

            //移除最後一個元素
            _digits = _digits[..^1];
            UpdateDisplay();
        }

        public event Action<string>? PhoneSubmitted;

        private void SubmitNumber()
        {
            if (!PhoneNumberHelper.IsValid(_digits))
            {
                MessageBox.Show("格式錯誤，請重新輸入", "格式錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ResetInput();
                return;
            }

            string formatted = PhoneNumberHelper.Format(_digits);

            // 通知外部（Form1）將正確號碼送到第二頁
            PhoneSubmitted?.Invoke(formatted);

            ResetInput();
        }

        private void ResetInput()
        {
            _digits = string.Empty;
            label1.Text = string.Empty;
        }

        private void UpdateDisplay()
        {
            label1.Text = string.IsNullOrEmpty(_digits)
                ? string.Empty
                : PhoneNumberHelper.Format(_digits);
        }
    }
}