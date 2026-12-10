using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MyWinFormsDemo
{
    public partial class SecondTabView : UserControl
    {
        private readonly List<string> _contacts = new();

        public SecondTabView()
        {
            InitializeComponent();

            // 點選「刪除聯絡人」按鈕，直接刪除目前選取的號碼
            button1.Click += (_, _) => DeleteSelectedContact();

            // 若想「雙擊號碼直接刪除」，可保留下面這行；若怕誤刪可拿掉
            listBox1.DoubleClick += (_, _) => DeleteSelectedContact();

            RefreshListBox();
        }

        public void AddPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return;

            string trimmed = phoneNumber.Trim();
            if (_contacts.Contains(trimmed))
            {
                MessageBox.Show($"此電話號碼已輸入過：{trimmed}", "重複號碼", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _contacts.Add(trimmed);
            RefreshListBox();
            MessageBox.Show($"已新增聯絡人：{trimmed}", "新增完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeleteSelectedContact()
        {
            int selectedIndex = listBox1.SelectedIndex;

            if (selectedIndex < 0 || selectedIndex >= _contacts.Count)
            {
                MessageBox.Show("請先在清單中點選要刪除的電話號碼", "尚未選取", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string removed = _contacts[selectedIndex];
            _contacts.RemoveAt(selectedIndex);
            RefreshListBox();

            MessageBox.Show($"已刪除聯絡人：{removed}", "刪除完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RefreshListBox()
        {
            listBox1.BeginUpdate();
            listBox1.Items.Clear();

            if (_contacts.Count == 0)
            {
                listBox1.Items.Add("目前無新增聯絡人");
                listBox1.Enabled = false;
            }
            else
            {
                listBox1.Enabled = true;
                foreach (var contact in _contacts)
                {
                    listBox1.Items.Add(contact);
                }
            }

            listBox1.EndUpdate();
        }
    }
}