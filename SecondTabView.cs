using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace MyWinFormsDemo
{
    public partial class SecondTabView : UserControl
    {
        private readonly List<string> _contacts = new();

        public SecondTabView()
        {
            InitializeComponent();

            button1.Click += (_, _) => DeleteContactFromInput();

            RefreshDisplay();
        }

        public void AddPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return;

            string trimmed = phoneNumber.Trim();
            if (!_contacts.Contains(trimmed))
            {
                _contacts.Add(trimmed);
                RefreshDisplay();
            }
        }

        private void DeleteContactFromInput()
        {
            string rawInput = textBox1.Text.Trim();
            string inputDigits = NormalizeDigits(rawInput);

            if (string.IsNullOrEmpty(inputDigits))
            {
                MessageBox.Show("請先在輸入框填入要刪除的電話號碼", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 比對格式化號碼或純數字，避免使用者沒打橫線就找不到
            int index = _contacts.FindIndex(item =>
                item.Equals(rawInput, StringComparison.OrdinalIgnoreCase) ||
                NormalizeDigits(item) == inputDigits);

            if (index < 0)
            {
                MessageBox.Show("找不到這筆聯絡人電話", "查無資料", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _contacts.RemoveAt(index);
            textBox1.Clear();
            RefreshDisplay();
            MessageBox.Show("已刪除該筆聯絡人", "刪除完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string NormalizeDigits(string value)
        {
            return new string(value.Where(char.IsDigit).ToArray());
        }

        private void RefreshDisplay()
        {
            // 若顯示清單的 Label 名稱不是 label2，請改成你的 Label 名稱
            label2.Text = _contacts.Count == 0
                ? "目前無新增聯絡人"
                : string.Join(Environment.NewLine, _contacts);
        }
    }
}