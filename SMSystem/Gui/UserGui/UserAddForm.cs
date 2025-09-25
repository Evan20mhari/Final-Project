
using SMSystem.Code;
using SMSystem.Core;
using SMSystem.Data;
using SMSystem.Gui.OtherGui;
using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMSystem.Gui.UserGui
{
    public partial class UserAddForm : Form
    {
        // Fields
        private readonly int id;
        private readonly UserUserControl userUserControl;
        private readonly LoadingUser loading;
        private IDataHelper<User> _dataHelper;
        private User user;
        private int ResultAddOrEdit;
        private readonly PasswordHasher _passwordHasher;
        private ErrorProvider errorProvider;

        public bool IsUsersEmpty { get; }

        // Constructors
        public UserAddForm(int Id, UserUserControl userUserControl, bool IsUsersEmpty)
        {
            InitializeComponent();
            // Set Property Instance
            id = Id;
            this.userUserControl = userUserControl;
            this.IsUsersEmpty = IsUsersEmpty;
            loading = LoadingUser.Instance();
            _dataHelper = (IDataHelper<User>)ContainerConfig.ObjectType("User");
            _passwordHasher = new PasswordHasher();

            // Initialize error provider
            errorProvider = new ErrorProvider();
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            // Set up validation events
            SetupValidation();

            // Set DataFields for Edit mode
            if (id > 0)
            {
                SetDataToFileds();
            }
        }

        private void SetupValidation()
        {
            // Real-time validation events
            textBoxName.TextChanged += ValidateName;
            textBoxUserName.TextChanged += ValidateUserName;
            textBoxPassword.TextChanged += ValidatePassword;
            
        }

        private void ValidateName(object sender, EventArgs e)
        {
            bool isValid = !string.IsNullOrWhiteSpace(textBoxName.Text) &&
                          textBoxName.Text.Length >= 2 &&
                          textBoxName.Text.Length <= 100;

            errorProvider.SetError(textBoxName, isValid ? "" : "الاسم يجب أن يكون بين 2 و 100 حرف");
            textBoxName.BackColor = isValid ? System.Drawing.Color.White : System.Drawing.Color.LightPink;
        }

        private void ValidateUserName(object sender, EventArgs e)
        {
            bool isValid = !string.IsNullOrWhiteSpace(textBoxUserName.Text) &&
                          textBoxUserName.Text.Length >= 3 &&
                          textBoxUserName.Text.Length <= 50 &&
                          Regex.IsMatch(textBoxUserName.Text, @"^[a-zA-Z0-9_]+$");

            errorProvider.SetError(textBoxUserName, isValid ? "" : "اسم المستخدم يجب أن يكون بين 3 و 50 حرف (أحرف انجليزية، أرقام، _ فقط)");
            textBoxUserName.BackColor = isValid ? System.Drawing.Color.White : System.Drawing.Color.LightPink;
        }

        private void ValidatePassword(object sender, EventArgs e)
        {
            bool isValid = IsPasswordValid(textBoxPassword.Text);

            errorProvider.SetError(textBoxPassword, isValid ? "" : "كلمة السر يجب أن تكون 6 أحرف على الأقل");
            textBoxPassword.BackColor = isValid ? System.Drawing.Color.White : System.Drawing.Color.LightPink;
        }

        private void ValidateRole(object sender, EventArgs e)
        {
            bool isValid = comboBoxRole.SelectedItem != null;
            errorProvider.SetError(comboBoxRole, isValid ? "" : "يجب اختيار الصلاحية");
        }

        private bool IsPasswordValid(string password)
        {
            return !string.IsNullOrWhiteSpace(password) && password.Length >= 6;
        }

        // Events
        private void buttonSave_Click(object sender, EventArgs e)
        {
            // Validate all fields before proceeding
            if (!ValidateAllFields())
            {
                MessageCollection.ShowEmptyFields();
                return;
            }

            loading.Show();

            // Check if add or edit
            if (id == 0)
            {
                AddData();
            }
            else
            {
                EditData();
            }
            loading.Hide();
        }

        #region Methods
        private bool ValidateAllFields()
        {
            // Trigger validation for all fields
            ValidateName(textBoxName, EventArgs.Empty);
            ValidateUserName(textBoxUserName, EventArgs.Empty);
            ValidatePassword(textBoxPassword, EventArgs.Empty);
            ValidateRole(comboBoxRole, EventArgs.Empty);

            return !string.IsNullOrWhiteSpace(textBoxName.Text) &&
                   !string.IsNullOrWhiteSpace(textBoxUserName.Text) &&
                   !string.IsNullOrWhiteSpace(textBoxPassword.Text) &&
                   comboBoxRole.SelectedItem != null &&
                   IsPasswordValid(textBoxPassword.Text);
        }

        private async void AddData()
        {
            try
            {
                // Set Data with hashed password
                SetDataForAdd();

                // Send data and get result
                ResultAddOrEdit = await Task.Run(() => _dataHelper.Add(user));

                // Check the result of process
                if (ResultAddOrEdit == 1) // Successfully
                {
                    // Show Notification
                    MessageCollection.ShowAddNotification();
                    ClearFields();
                    // Update View
                    userUserControl.LoadData();
                    Close();
                }
                else // End with database error
                {
                    MessageCollection.ShowServerMessage();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void EditData()
        {
            try
            {
                // Set Data with hashed password if password was changed
                SetDataForEdit();

                ResultAddOrEdit = await Task.Run(() => _dataHelper.Edit(user));

                // Check the result of process
                if (ResultAddOrEdit == 1) // Successfully
                {
                    // Show Notification
                    MessageCollection.ShowEditNotification();
                    // Update View
                    userUserControl.LoadData();
                    Close();
                }
                else // End with database error
                {
                    MessageCollection.ShowServerMessage();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            textBoxName.Clear();
            textBoxUserName.Clear();
            textBoxPassword.Clear();
            comboBoxRole.SelectedIndex = -1;
        }

        private async void SetDataToFileds()
        {
            if (_dataHelper.IsDbConnect())
            {
                user = await Task.Run(() => _dataHelper.Find(id));
                if (user != null)
                {
                    textBoxName.Text = user.FullName;
                    textBoxUserName.Text = user.UserName;
                   
                    textBoxPassword.Text = "";
                    textBoxPassword.PlaceholderText = "اتركه فارغاً للحفاظ على كلمة السر الحالية";
                    comboBoxRole.SelectedItem = user.Role;
                }
            }
            else
            {
                MessageCollection.ShowServerMessage();
            }
        }

        private void SetDataForAdd()
        {
            // Hash the password using SHA-256 before storing
            var hasher = new PasswordHasher();
            string hashedPassword = hasher.HashPassword(textBoxPassword.Text);

            user = new User
            {
                FullName = textBoxName.Text.Trim(),
                UserName = textBoxUserName.Text.Trim(),
                Password = hashedPassword, // Store hashed password
                Role = comboBoxRole.SelectedItem.ToString(),
            };
        }

        private void SetDataForEdit()
        {
            user = new User
            {
                Id = this.id,
                FullName = textBoxName.Text.Trim(),
                UserName = textBoxUserName.Text.Trim(),
                Role = comboBoxRole.SelectedItem.ToString()
            };

            // Only update password if a new one was provided
            if (!string.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                var hasher = new PasswordHasher();
                user.Password = hasher.HashPassword(textBoxPassword.Text);
            }
        
        }

        private bool IsRequiredFiledEmpty()
        {
            return string.IsNullOrWhiteSpace(textBoxName.Text) ||
                   string.IsNullOrWhiteSpace(textBoxUserName.Text) ||
                   (id == 0 && string.IsNullOrWhiteSpace(textBoxPassword.Text)) || // Password required only for new users
                   comboBoxRole.SelectedItem == null;
        }
        #endregion

        private void UserAddForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (IsUsersEmpty)
            {
                Application.Exit();
                MessageBox.Show("اعد تشغيل البرنامج لطفا");
            }
        }

        private void UserAddForm_Load(object sender, EventArgs e)
        {
            // Additional initialization if needed
        }
        
    } 
}
        
    
        

       

