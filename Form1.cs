using System.Windows.Forms;

namespace MyWinFormsDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupTabs();
        }

        private void SetupTabs()
        {
            var firstTab = new FirstTabView();
            var secondTab = new SecondTabView();

            // 分頁 1 送出正確號碼時，新增到分頁 2 的 label2
            firstTab.PhoneSubmitted += secondTab.AddPhoneNumber;

            var tabControl = new TabControl
            {
                Dock = DockStyle.Fill
            };

            var page1 = new TabPage("Home");
            page1.Controls.Add(firstTab);

            var page2 = new TabPage("Contacts");
            page2.Controls.Add(secondTab);

            tabControl.TabPages.Add(page1);
            tabControl.TabPages.Add(page2);

            Controls.Add(tabControl);

            int contentWidth = Math.Max(firstTab.Width, secondTab.Width);
            int contentHeight = Math.Max(firstTab.Height, secondTab.Height);
            int tabHeaderHeight = tabControl.ItemSize.Height + 12;

            ClientSize = new Size(contentWidth + 16, contentHeight + tabHeaderHeight + 16);
        }
    }
}