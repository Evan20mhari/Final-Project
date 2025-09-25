
using SMSystem.Code;
using SMSystem.Core;
using SMSystem.Data;
using SMSystem.Gui.OtherGui;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMSystem.Gui.UserGui
{
    public partial class UserLogin : Form
    {
        // Fields
        private readonly LoadingUser loading;
        private IDataHelper<User> _dataHelper;
        private User user;
        private readonly PasswordHasher _passwordHasher;
        private bool IsLogin;

        public bool IsUsersEmpty { get; }

        // Constructors
        public UserLogin()
        {
            InitializeComponent();
            loading = LoadingUser.Instance();
            _dataHelper = (IDataHelper<User>)ContainerConfig.ObjectType("User");
            _passwordHasher = new PasswordHasher();
        }

        // Events
        private async void buttonSave_Click(object sender, EventArgs e)
        {
            // Check requirements of fields
            if (IsRequiredFiledEmpty())
            {
                MessageCollection.ShowEmptyFields();
                return;
            }

            loading.Show();

            // Login
            var userName = textBoxUserName.Text.Trim();
            var password = textBoxPassword.Text;
            var loginState = await Task.Run(() => LogIn(userName, password));

            if (loginState == 1)
            {
                // Log in successful
                Main main = new Main();
                Properties.Settings.Default.User = user.FullName;
                Properties.Settings.Default.Role = user.Role;
                Properties.Settings.Default.Save();
                main.Show();
                IsLogin = true;
                this.Close();
            }
            else if (loginState == 2)
            {
                // Show Login Invalid User
                MessageBox.Show("معلومات المستخدم التي ادخلتها غير صحيحة. اتصل بمدير النظام لتزويدك بمعلومات تسجيل الدخول",
                    "خطأ في معلومات المستخدم", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Server Connection Error
                MessageCollection.ShowServerMessage();
            }
            loading.Hide();
        }

        private void UserAddForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!IsLogin)
            {
                Application.Exit();
            }
        }

        #region Methods
        private bool IsRequiredFiledEmpty()
        {
            return string.IsNullOrWhiteSpace(textBoxPassword.Text) ||
                   string.IsNullOrWhiteSpace(textBoxUserName.Text);
        }

        /// <summary>
        /// This Method Check Login State 
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns>1 if login, 2 if invalid user login data, 3 server error</returns>
        private int LogIn(string userName, string password)
        {
            if (_dataHelper.IsDbConnect())
            {
                try
                {
                    var users = _dataHelper.GetData();
                    user = users.FirstOrDefault(x => x.UserName == userName);

                    if (user != null && user.Id > 0)
                    {
                        // Verify the password using hashing
                        if (_passwordHasher.VerifyPassword(password, user.Password))
                        {
                            return 1; // Login successful
                        }
                    }
                    return 2; // Invalid credentials
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Login error: {ex.Message}");
                    return 2;
                }
            }
            else
            {
                return 3; // Server error
            }
        }
        #endregion

        private void UserLogin_Load(object sender, EventArgs e)
        {
            // Initialization code if needed
        }

        private void linkLabelCreateAccount_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            UserAddForm createAccountForm = new UserAddForm(0, new UserUserControl(), false);
            this.Hide();
            createAccountForm.Show();
        }

        // Add input validation for login form
        private void textBoxUserName_TextChanged(object sender, EventArgs e)
        {
            ValidateLoginFields();
        }

        private void textBoxPassword_TextChanged(object sender, EventArgs e)
        {
            ValidateLoginFields();
        }

        private void ValidateLoginFields()
        {
            bool isValid = !string.IsNullOrWhiteSpace(textBoxUserName.Text) &&
                          !string.IsNullOrWhiteSpace(textBoxPassword.Text);

            buttonSave.Enabled = isValid;
        }
    }
}