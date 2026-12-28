using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.comman;

namespace WeightB
{
    public sealed class frmLogin : Form
    {
        private readonly TextBox userTextBox;
        private readonly TextBox passwordTextBox;
        private readonly Label errorLabel;
        private readonly login loginService = new login();

        public frmLogin()
        {
            Text = "WeightB Login";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(360, 190);

            Label userLabel = new Label
            {
                AutoSize = true,
                Location = new Point(24, 28),
                Text = "User name:"
            };
            userTextBox = new TextBox
            {
                Location = new Point(120, 24),
                Size = new Size(210, 24)
            };

            Label passwordLabel = new Label
            {
                AutoSize = true,
                Location = new Point(24, 68),
                Text = "Password:"
            };
            passwordTextBox = new TextBox
            {
                Location = new Point(120, 64),
                Size = new Size(210, 24),
                UseSystemPasswordChar = true
            };

            errorLabel = new Label
            {
                AutoSize = true,
                ForeColor = Color.Red,
                Location = new Point(120, 96),
                Text = "",
                Visible = false
            };

            Button loginButton = new Button
            {
                Location = new Point(120, 130),
                Size = new Size(100, 30),
                Text = "Login"
            };
            loginButton.Click += LoginButton_Click;

            Button cancelButton = new Button
            {
                Location = new Point(230, 130),
                Size = new Size(100, 30),
                Text = "Cancel",
                DialogResult = DialogResult.Cancel
            };

            Controls.Add(userLabel);
            Controls.Add(userTextBox);
            Controls.Add(passwordLabel);
            Controls.Add(passwordTextBox);
            Controls.Add(errorLabel);
            Controls.Add(loginButton);
            Controls.Add(cancelButton);
            AcceptButton = loginButton;
            CancelButton = cancelButton;
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            string user = userTextBox.Text.Trim();
            string password = passwordTextBox.Text.Trim();

            if (user.Length == 0)
            {
                MessageBox.Show("Please fill user name.");
                userTextBox.Focus();
                return;
            }

            if (password.Length == 0)
            {
                MessageBox.Show("Password cannot be blank.");
                passwordTextBox.Focus();
                return;
            }

            try
            {
                DataTable userDetails = loginService.GetPass(user);
                if (userDetails == null || userDetails.Rows.Count == 0)
                {
                    MessageBox.Show("User was not found or could not be loaded from ISLDB_2627_B.");
                    return;
                }

                DataRow userRow = userDetails.Rows[0];
                string databasePassword = Convert.ToString(userRow["PASSWD3"]);
                DateTime validityDate = Convert.ToDateTime(userRow["VALIDITY_DATE"]);
                DateTime databaseDate = Convert.ToDateTime(userRow["CURDATE"]);
                int isLoggedIn = Convert.ToInt32(userRow["ISLogin"]);
                string machine = Convert.ToString(userRow["Machine"]);
                string isActive = Convert.ToString(userRow["isactive"]);

                Constr.currentuser = Convert.ToString(userRow["USER_LOGIN"]);
                Constr.UserName = Convert.ToString(userRow["USER_NAME"]);

                if (isLoggedIn != 0 &&
                    !string.Equals(SystemInfo.GetHostName(), machine, StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(user, "SU", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("User is already logged in on " + machine + ".");
                    return;
                }

                if (validityDate.Date < databaseDate.Date)
                {
                    MessageBox.Show("User validity date expired.");
                    return;
                }

                if (isActive != "1")
                {
                    MessageBox.Show("User is not active.");
                    return;
                }

                if (!string.Equals(databasePassword.Trim(), password, StringComparison.OrdinalIgnoreCase))
                {
                    errorLabel.Text = "Invalid user name or password.";
                    errorLabel.Visible = true;
                    passwordTextBox.SelectAll();
                    passwordTextBox.Focus();
                    return;
                }

                Constr.logintime = DateTime.Now;
                Constr.constr = Constr.consec;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login failed: " + ex.Message, "WeightB Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
