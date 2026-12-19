using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the main screen.
    public class MainForm : BaseForm
    {
        // Keep the controls and form state.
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

        // Set up the main.
        public MainForm()
        {
            Current = this;
            Text = "Student Assessment System";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1100, 650);
            BackColor = Theme.Background;
            BuildLayout();
            BuildNavigation();
            // Handle the load event.
            Load += delegate
            {
                ShowPage(HomeFormName());
            };
        }

        // Show page.
        public void ShowPage(string formName)
        {
            PageForm page = CreateByName<PageForm>(formName);
            if (page != null)
                ShowPage(page);
        }

        // Show page.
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
            RefreshAcademicTerm();
        }

        // Refresh the header from the saved current academic term.
        public void RefreshAcademicTerm()
        {
            try
            {
                termLabel.Text = AppSession.Instance.Term;
            }
            catch (Exception)
            {
                // Keep navigation usable if the database is unavailable.
                termLabel.Text = "Academic term unavailable";
            }
        }

        // Show dialog by name.
        public void ShowDialogByName(string formName)
        {
            Form form = CreateByName<Form>(formName);
            if (form != null)
                form.ShowDialog(this);
        }

        // Build layout.
        private void BuildLayout()
        {
            Panel brand = new Panel { Dock = DockStyle.Top, Height = 94,
                BackColor = Theme.PrimaryDark, Padding = new Padding(12) };
            PictureBox logo = new PictureBox { Size = new Size(38, 38),
                Location = new Point(14, 22), SizeMode = PictureBoxSizeMode.Zoom };
            byte[] sealBytes = Convert.FromBase64String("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");
            using (MemoryStream stream = new MemoryStream(sealBytes))
                using (Image original = Image.FromStream(stream))
                    logo.Image = new Bitmap(original);
            Image sidebarSeal = logo.Image;
            // Handle the logo disposed event.
            logo.Disposed += delegate
            {
                sidebarSeal.Dispose();
            };
            Label college = new Label { Text = "UM TAGUM COLLEGE", Location = new Point(61, 14),
                Size = new Size(160, 19), Font = Theme.Bold, ForeColor = Theme.OnNavy };
            Label brandTitle = new Label { Text = "Student Assessment\nSystem", Location = new Point(61, 34),
                Size = new Size(165, 42), Font = Theme.CardTitle, ForeColor = Color.White };
            brand.Controls.Add(logo);
            brand.Controls.Add(college);
            brand.Controls.Add(brandTitle);
            // Handle the brand paint event.
            brand.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen pen = new Pen(Theme.SidebarHover))
                    e.Graphics.DrawLine(pen, 12, brand.Height - 1, brand.Width - 12, brand.Height - 1);
            };

            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 230;
            sidebar.BackColor = Theme.PrimaryDark;
            navFlow.Dock = DockStyle.Fill;
            navFlow.FlowDirection = FlowDirection.TopDown;
            navFlow.WrapContents = false;
            navFlow.AutoScroll = true;
            navFlow.Padding = new Padding(10, 9, 8, 8);
            navFlow.BackColor = Theme.PrimaryDark;
            sidebar.Controls.Add(navFlow);
            sidebar.Controls.Add(brand);

            topBar.Dock = DockStyle.Top;
            topBar.Height = 64;
            topBar.BackColor = Color.White;
            topBar.Padding = new Padding(24, 0, 20, 0);
            // Handle the top bar paint event.
            topBar.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen pen = new Pen(Theme.Border))
                    e.Graphics.DrawLine(pen, 0, topBar.Height - 1, topBar.Width, topBar.Height - 1);
            };
            breadcrumbLabel.Dock = DockStyle.Fill;
            breadcrumbLabel.TextAlign = ContentAlignment.MiddleLeft;
            breadcrumbLabel.Font = Theme.Bold;
            breadcrumbLabel.AutoEllipsis = true;
            breadcrumbLabel.ForeColor = Theme.Text;
            termLabel.Dock = DockStyle.Right;
            termLabel.Width = 220;
            termLabel.TextAlign = ContentAlignment.MiddleRight;
            termLabel.ForeColor = Theme.Muted;
            termLabel.AutoEllipsis = true;
            termLabel.Text = "Loading academic term...";
            userLabel.Dock = DockStyle.Right;
            userLabel.Width = 200;
            userLabel.TextAlign = ContentAlignment.MiddleRight;
            userLabel.Font = Theme.Bold;
            userLabel.ForeColor = Theme.Primary;
            userLabel.AutoEllipsis = true;
            userLabel.Cursor = Cursors.Hand;
            userLabel.Text = AppSession.Instance.FullName + "  (" + AppSession.Instance.Role + ")  \u25BE";
            ToolTip identity = new ToolTip();
            identity.SetToolTip(userLabel, userLabel.Text);
            identity.SetToolTip(termLabel, termLabel.Text);
            // Keep the tooltip synchronized with the header.
            termLabel.TextChanged += delegate
            {
                identity.SetToolTip(termLabel, termLabel.Text);
            };
            // Handle the disposed event.
            Disposed += delegate
            {
                identity.Dispose();
            };
            // Handle the user label click event.
            userLabel.Click += delegate
            {
                ShowUserMenu();
            };
            topBar.Controls.Add(breadcrumbLabel);
            topBar.Controls.Add(userLabel);
            topBar.Controls.Add(termLabel);

            content.Dock = DockStyle.Fill;
            content.BackColor = Theme.Background;
            Controls.Add(content);
            Controls.Add(topBar);
            Controls.Add(sidebar);
        }

        // Build navigation.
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

        // Handle home form name.
        private string HomeFormName()
        {
            // Check the user role.
            if (AppSession.Instance.Role == UserRole.Admin)
                return "AdminDashboardForm";
            // Check the user role.
            if (AppSession.Instance.Role == UserRole.Teacher)
                return "TeacherDashboardForm";
            return "StudentDashboardForm";
        }

        // Add nav.
        private void AddNav(string text, string formName)
        {
            Button button = new Button { Text = text, Width = 193, Height = 37, FlatStyle = FlatStyle.Flat,
                Font = Theme.Bold, UseVisualStyleBackColor = false,
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0),
                BackColor = Theme.PrimaryDark, ForeColor = Theme.OnNavy, Cursor = Cursors.Hand,
                Margin = new Padding(0, 2, 0, 2), FlatAppearance = { BorderSize = 0,
                    MouseOverBackColor = Theme.SidebarHover, MouseDownBackColor = Theme.Primary } };
            UiHelper.RoundButton(button);
            // Handle the button click event.
            button.Click += delegate
            {
                ShowPage(formName);
            };
            navButtons[formName] = button;
            navFlow.Controls.Add(button);
        }

        // Add section.
        private void AddSection(string text)
        {
            navFlow.Controls.Add(new Label { Text = text, AutoSize = false, Width = 193, Height = 43,
                ForeColor = Color.White, Font = Theme.NavSection, TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(12, 0, 0, 5) });
        }

        // Handle highlight.
        private void Highlight(string key)
        {
            // Process each item.
            foreach (KeyValuePair<string, Button> item in navButtons)
            {
                bool active = item.Key == key;
                item.Value.BackColor = active ? Theme.Primary : Theme.PrimaryDark;
                item.Value.ForeColor = active ? Color.White : Theme.OnNavy;
                item.Value.FlatAppearance.MouseOverBackColor = active ? Theme.HeaderEnd : Theme.SidebarHover;
            }
        }

        // Show user menu.
        private void ShowUserMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Change Password", null, delegate
            {
                ShowDialogByName("ChangePasswordForm");
            });
            menu.Items.Add("Log Out", null, delegate
            {
                if (!Confirm("Log out of the Student Assessment System?"))
                    return;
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

        // Handle form closed.
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (currentPage != null)
                currentPage.Dispose();
            Current = null;
            base.OnFormClosed(e);
        }
    }
}
