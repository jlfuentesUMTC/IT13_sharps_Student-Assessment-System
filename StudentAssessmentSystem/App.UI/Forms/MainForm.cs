using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class MainForm : BaseForm
    {
        public static MainForm Current { get; private set; }
        public bool LoggedOut { get; private set; }

        private readonly Panel sidebar = new Panel();
        private readonly Panel topBar = new Panel();
        private readonly Panel content = new Panel();
        private readonly FlowLayoutPanel navFlow = new FlowLayoutPanel();
        private readonly Label breadcrumbLabel = new Label();
        private readonly Label termLabel = new Label();
        private readonly Label userLabel = new Label();
        private readonly Dictionary<string, Button> navButtons = new Dictionary<string, Button>();
        private PageForm currentPage;

        public MainForm()
        {
            Current = this;
            Text = "Student Assessment System";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1100, 650);
            BackColor = Theme.Background;
            BuildLayout();
            BuildNavigation();
            Load += delegate { ShowPage(HomeFormName()); };
        }

        public void ShowPage(string formName)
        {
            PageForm page = CreateByName<PageForm>(formName);
            if (page != null) ShowPage(page);
        }

        public void ShowPage(PageForm page)
        {
            if (currentPage != null)
            {
                content.Controls.Remove(currentPage);
                currentPage.Dispose();
            }
            currentPage = page;
            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            content.Controls.Add(page);
            page.Show();
            breadcrumbLabel.Text = "Student Assessment System  /  " + page.Text;
            Highlight(page.NavKey);
        }

        public void ShowDialogByName(string formName)
        {
            Form form = CreateByName<Form>(formName);
            if (form != null) form.ShowDialog(this);
        }

        private void BuildLayout()
        {
            Label brand = new Label { Text = "Student Assessment\nSystem", Dock = DockStyle.Top, Height = 68,
                Font = new Font("Segoe UI Semibold", 11F), ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(16, 0, 0, 0) };

            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 230;
            sidebar.BackColor = Theme.PrimaryDark;
            navFlow.Dock = DockStyle.Fill;
            navFlow.FlowDirection = FlowDirection.TopDown;
            navFlow.WrapContents = false;
            navFlow.AutoScroll = true;
            navFlow.Padding = new Padding(8, 8, 8, 8);
            sidebar.Controls.Add(navFlow);
            sidebar.Controls.Add(brand);

            topBar.Dock = DockStyle.Top;
            topBar.Height = 58;
            topBar.BackColor = Color.White;
            topBar.Padding = new Padding(16, 0, 16, 0);
            breadcrumbLabel.Dock = DockStyle.Fill;
            breadcrumbLabel.TextAlign = ContentAlignment.MiddleLeft;
            breadcrumbLabel.Font = Theme.Bold;
            termLabel.Dock = DockStyle.Right;
            termLabel.Width = 220;
            termLabel.TextAlign = ContentAlignment.MiddleRight;
            termLabel.ForeColor = Theme.Muted;
            termLabel.Text = AppSession.Instance.Term;
            userLabel.Dock = DockStyle.Right;
            userLabel.Width = 200;
            userLabel.TextAlign = ContentAlignment.MiddleRight;
            userLabel.Font = Theme.Bold;
            userLabel.Cursor = Cursors.Hand;
            userLabel.Text = AppSession.Instance.FullName + "  (" + AppSession.Instance.Role + ")  \u25BE";
            userLabel.Click += delegate { ShowUserMenu(); };
            topBar.Controls.Add(breadcrumbLabel);
            topBar.Controls.Add(userLabel);
            topBar.Controls.Add(termLabel);

            content.Dock = DockStyle.Fill;
            content.BackColor = Theme.Background;
            Controls.Add(content);
            Controls.Add(topBar);
            Controls.Add(sidebar);
        }

        private void BuildNavigation()
        {
            switch (AppSession.Instance.Role)
            {
                case UserRole.Admin:
                    AddNav("Dashboard", "AdminDashboardForm");
                    AddNav("User Management", "UserManagementForm");
                    AddNav("System Configuration", "SystemConfigurationForm");
                    AddNav("Database Management", "DatabaseManagementForm");
                    AddSection("ACADEMIC SETUP");
                    AddNav("Academic Terms", "AcademicTermManagementForm");
                    AddNav("Subjects / Courses", "SubjectManagementForm");
                    AddNav("Sections", "SectionManagementForm");
                    AddNav("Student Information", "StudentInformationForm");
                    AddNav("Teacher Assignment", "TeacherAssignmentForm");
                    AddSection("TEACHER TOOLS");
                    AddNav("Question Bank", "QuestionBankForm");
                    AddNav("Tests", "TestListForm");
                    AddNav("Item Analysis", "ItemAnalysisViewerForm");
                    AddNav("Reports", "ReportViewerForm");
                    break;
                case UserRole.Teacher:
                    AddNav("Dashboard", "TeacherDashboardForm");
                    AddNav("Topics", "TopicManagementForm");
                    AddNav("Question Bank", "QuestionBankForm");
                    AddNav("Tests", "TestListForm");
                    AddNav("Test Administration", "TestAdministrationPanelForm");
                    AddNav("Test Results", "TestResultsForm");
                    AddNav("Item Analysis", "ItemAnalysisViewerForm");
                    AddNav("Class Performance", "ClassPerformanceForm");
                    AddNav("Reports", "ReportViewerForm");
                    break;
                default:
                    AddNav("Dashboard", "StudentDashboardForm");
                    AddNav("Available Tests", "AvailableTestsForm");
                    AddNav("Performance History", "PerformanceHistoryForm");
                    AddNav("Reports", "ReportViewerForm");
                    break;
            }
        }

        private string HomeFormName()
        {
            if (AppSession.Instance.Role == UserRole.Admin) return "AdminDashboardForm";
            if (AppSession.Instance.Role == UserRole.Teacher) return "TeacherDashboardForm";
            return "StudentDashboardForm";
        }

        private void AddNav(string text, string formName)
        {
            Button button = new Button { Text = text, Width = 210, Height = 36, FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0),
                BackColor = Theme.PrimaryDark, ForeColor = Color.White, Cursor = Cursors.Hand,
                Margin = new Padding(0, 1, 0, 1), FlatAppearance = { BorderSize = 0 } };
            button.Click += delegate { ShowPage(formName); };
            navButtons[formName] = button;
            navFlow.Controls.Add(button);
        }

        private void AddSection(string text)
        {
            navFlow.Controls.Add(new Label { Text = text, AutoSize = false, Width = 210, Height = 30,
                ForeColor = Theme.PrimaryLight, Font = Theme.Small, TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(10, 0, 0, 2) });
        }

        private void Highlight(string key)
        {
            foreach (KeyValuePair<string, Button> item in navButtons)
            {
                bool active = item.Key == key;
                item.Value.BackColor = active ? Color.White : Theme.PrimaryDark;
                item.Value.ForeColor = active ? Theme.Primary : Color.White;
            }
        }

        private void ShowUserMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Change Password", null, delegate { ShowDialogByName("ChangePasswordForm"); });
            menu.Items.Add("Log Out", null, delegate
            {
                if (!Confirm("Log out of the Student Assessment System?")) return;
                LoggedOut = true;
                AppSession.Instance.Logout();
                Close();
            });
            menu.Show(userLabel, new Point(0, userLabel.Height));
        }

        private T CreateByName<T>(string formName) where T : Form
        {
            Type type = Type.GetType("App.UI.Forms." + formName);
            if (type == null || !typeof(T).IsAssignableFrom(type))
            {
                ShowError(formName + " is not available.");
                return null;
            }
            return (T)Activator.CreateInstance(type);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (currentPage != null) currentPage.Dispose();
            Current = null;
            base.OnFormClosed(e);
        }
    }
}
