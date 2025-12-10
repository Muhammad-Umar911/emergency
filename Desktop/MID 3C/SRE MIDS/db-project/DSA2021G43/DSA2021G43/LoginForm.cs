using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
namespace DSA2021G43
{
    public partial class LoginForm : Form
    {
        private const string Admin_Name = "admin";
        private const string Admin_Pin = "admin";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void Login_btn_Click(object sender, EventArgs e)
        {
            string username = username_input.Text;
            string password = password_input.Text;

            username_input.Text = "";
            password_input.Text = "";

            if (username != "" && password != "")
            {
                if (admin_rb.Checked)
                {
                    if (username == Admin_Name && password == Admin_Pin)
                    {
                        AdminForm adminForm = new AdminForm();
                        adminForm.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Invalid admin name and password");
                    }
                }
                else if (staff_rb.Checked)
                {
                    CallReceiverManager callReceiverManager = CallReceiverManager.getInstance();
                    bool isVerified = false;
                    string id = "";

                    foreach (CallReceiver callReceiver in callReceiverManager.callReceivers.Values)
                    {
                        if (callReceiver.Name == username && callReceiver.Password == password)
                        {
                            isVerified = true;
                            id = callReceiver.ID;
                            break;
                        }
                    }

                    if (isVerified)
                    {
                        StaffForm staffForm = new StaffForm(id);
                        staffForm.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("invalid staff name and password");
                    }
                }
            }
            else
            {
                MessageBox.Show("username and password both are required");
            }
        }

        private void call_btn_Click(object sender, EventArgs e)
        {
            CallerForm callerForm = new CallerForm();
            var thread = new Thread(() => { Application.Run(callerForm); });
            thread.Start();
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Load cities using RELATIVE PATH
            CityManager citymanager = CityManager.getInstance();
            CityManager.FilePath = Path.Combine(Application.StartupPath, "CSV Files", "cities.csv");
            citymanager.LoadCitiesData();
        }
    }
}
