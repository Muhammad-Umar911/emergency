using System;
using System.Linq;
using System.Windows.Forms;

namespace DSA2021G43
{
    public partial class AdminDashboardForm : Form
    {
        public AdminDashboardForm()
        {
            InitializeComponent();

            CityManager.FilePath =
         @"C:\Users\waqar\Desktop\DSA2021G43-Ambulane-Management-System\db-project\CSV Files\cities.csv";

            CityManager manager = CityManager.getInstance();
            manager.LoadCitiesData();

            // 2. Load other data
            CallReceiverManager callReceiverManager = CallReceiverManager.getInstance();
            DriverManager driverManager = DriverManager.getInstance();
            staff_members_lb.Text = (callReceiverManager.callReceivers.Count() + driverManager.drivers.Count()).ToString();

            CallCenterManager callCenterManager = CallCenterManager.getInstance();
            call_centers_lb.Text = callCenterManager.callCenters.Count().ToString();

            AmbulanceManager ambulanceManager = AmbulanceManager.getinstance();
            ambulances_lb.Text = ambulanceManager.ambulances.Count().ToString();
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
        }
    }
}
