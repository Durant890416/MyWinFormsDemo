using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;

namespace MyWinFormsDemo
{
    public partial class SecondTabView : UserControl
    {
        private readonly List<string> _contacts = new();

        private static readonly string StorageDirectory = LoadStorageDirectory();

        private static readonly string ContactsFilePath =
            Path.Combine(StorageDirectory, "contacts.json");

        private static string LoadStorageDirectory()
        {
            string iniFilePath = Path.Combine(
                AppContext.BaseDirectory,
                "MyWinFormsDemo.ini");

            try
            {
                string configuredDirectory = IniSettingsReader.ReadValue(
                    iniFilePath,
                    "Storage",
                    "Directory");
                string expandedDirectory =
                    Environment.ExpandEnvironmentVariables(configuredDirectory);

                if (string.IsNullOrWhiteSpace(expandedDirectory))
                    throw new InvalidDataException("Storage Directory 不可為空白。");

                return Path.GetFullPath(
                    expandedDirectory,
                    AppContext.BaseDirectory);
            }
            catch (Exception ex) when (
                ex is IOException or UnauthorizedAccessException or
                InvalidDataException or ArgumentException or
                NotSupportedException)
            {
                MessageBox.Show(
                    $"讀取 MyWinFormsDemo.ini 失敗：{ex.Message}",
                    "設定檔錯誤",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return Path.Combine(AppContext.BaseDirectory, "MyWinFormsDemo");
            }
        }

        public SecondTabView()
        {
            InitializeComponent();

            // 點選「刪除聯絡人」按鈕，直接刪除目前選取的號碼
            button1.Click += (_, _) => DeleteSelectedContact();

            // 若想「雙擊號碼直接刪除」，可保留下面這行；若怕誤刪可拿掉
            listBox1.DoubleClick += (_, _) => DeleteSelectedContact();
            LoadContacts();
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
            if (!TrySaveContacts())
            {
                _contacts.RemoveAt(_contacts.Count - 1);
                return;
            }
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
            if (!TrySaveContacts())
            {
                _contacts.Insert(selectedIndex, removed);
                return;
            }
            RefreshListBox();

            MessageBox.Show($"已刪除聯絡人：{removed}", "刪除完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadContacts()
        {
            if (!File.Exists(ContactsFilePath))
                return;

            try
            {
                string json = File.ReadAllText(ContactsFilePath);
                List<string>? savedContacts = JsonSerializer.Deserialize<List<string>>(json);

                if (savedContacts is null)
                {
                    MessageBox.Show("聯絡人檔案內容無效。", "載入失敗",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _contacts.AddRange(savedContacts);
            }
            catch (Exception ex) when (
                ex is IOException or UnauthorizedAccessException or JsonException)
            {
                MessageBox.Show($"讀取聯絡人檔案失敗：{ex.Message}", "載入失敗",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool TrySaveContacts()
        {
            try
            {
                Directory.CreateDirectory(StorageDirectory);
                string json = JsonSerializer.Serialize(
                    _contacts,
                    new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ContactsFilePath, json);
                return true;
            }
            catch (Exception ex) when (
                ex is IOException or UnauthorizedAccessException or JsonException)
            {
                MessageBox.Show($"儲存聯絡人失敗：{ex.Message}", "儲存失敗",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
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