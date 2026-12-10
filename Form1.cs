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

            var page1 = new TabPage("分頁 1");
            page1.Controls.Add(firstTab);

            var page2 = new TabPage("分頁 2");
            page2.Controls.Add(secondTab);

            tabControl.TabPages.Add(page1);
            tabControl.TabPages.Add(page2);

            Controls.Add(tabControl);
        }
    }
}