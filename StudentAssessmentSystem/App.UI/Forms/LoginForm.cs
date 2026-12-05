using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.BLL.Managers;
using App.UI.Controls;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public partial class LoginForm : BaseForm
    {
        public LoginForm()
        {
            InitializeComponent();
            BuildLogin();
        }

        private void BuildLogin()
        {
            Text = "Sign In";
            BackColor = Theme.Background;
            ClientSize = new Size(980, 640);
            MinimumSize = new Size(760, 560);

            CardPanel card = new CardPanel { Size = new Size(390, 450) };
            TextBox usernameTextBox = UiFactory.TextBox("", 320);
            TextBox passwordTextBox = UiFactory.TextBox("", 320); passwordTextBox.UseSystemPasswordChar = true;
            CheckBox showPasswordCheckBox = new CheckBox { Text = "Show password", AutoSize = true, ForeColor = Theme.Muted };
            Label errorLabel = UiFactory.Label(string.Empty, true, Theme.DangerText);
            Panel errorPanel = new Panel { Height = 42, Width = 322, BackColor = Theme.DangerBack, Visible = false, Padding = new Padding(8) };
            errorLabel.Dock = DockStyle.Fill; errorPanel.Controls.Add(errorLabel);
            Button signInButton = new Button { Text = "Sign In" };
            UiHelper.StyleButton(signInButton, ButtonKind.Primary);
            signInButton.Width = 322; signInButton.AutoSize = false;
            showPasswordCheckBox.CheckedChanged += delegate { passwordTextBox.UseSystemPasswordChar = !showPasswordCheckBox.Checked; };
            signInButton.Click += delegate
            {
                AuthResult result = AppServices.Auth.Login(usernameTextBox.Text, passwordTextBox.Text);
                if (!result.Success)
                {
                    errorLabel.Text = result.Message;
                    errorPanel.Visible = true;
                    return;
                }
                errorPanel.Visible = false;
                UserRole role = (UserRole)Enum.Parse(typeof(UserRole), result.User.RoleName);
                AppSession.Instance.Login(result.User.UserId, result.StudentId,
                    result.User.Username, result.User.FullName, role);
                Hide();
                using (MainForm main = new MainForm())
                {
                    main.ShowDialog(this);
                    if (main.LoggedOut)
                    {
                        passwordTextBox.Clear();
                        usernameTextBox.Focus();
                        Show();
                    }
                    else Close();
                }
            };
            AcceptButton = signInButton;

            FlowLayoutPanel content = UiFactory.Stack(
                new Label { Text = "Student Assessment System\nwith Item Analysis", AutoSize = true, Font = Theme.Title, ForeColor = Theme.Text, Margin = new Padding(0, 0, 0, 6) },
                UiFactory.Label("UM Tagum College", false, Theme.Muted),
                UiFactory.Field("Username", usernameTextBox), UiFactory.Field("Password", passwordTextBox),
                showPasswordCheckBox, errorPanel, signInButton,
                UiFactory.Label("Sample: carlo.reyes / Admin@123", false, Theme.Muted),
                UiFactory.Label("IT 13 C# Final Project", true, Theme.Muted));
            content.Dock = DockStyle.Fill; card.Controls.Add(content);

            Controls.Clear();
            Controls.Add(card);
            Action center = delegate
            {
                card.Left = (ClientSize.Width - card.Width) / 2;
                card.Top = (ClientSize.Height - card.Height) / 2;
            };
            Resize += delegate { center(); };
            center();
        }
    }
}
