namespace Ekspedisi
{
    public partial class MainForm : Form
    {

        public static MainForm Instance; // unutuk dipanggil dari UserController lain
        public MainForm()
        {
            InitializeComponent();
            Instance = this;
            menuStripUtama.Visible = false; // sembunyikan menu pada saat login
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadPage(new UcLogin());// pas awal dia akan langsung login
        }

        // FUNGSI INTI SPA: Mengganti halaman di dalam Panel
        public void LoadPage(UserControl uc)
        {
            pnlContainer.Controls.Clear();
            uc.Dock = DockStyle.Fill; // ini membuat tampilan dari dc yang DOCKnya fill menjadi lebar
            pnlContainer.Controls.Add(uc);
        }

        // Fungsi untuk merakit MenuStrip setelah Login
        public void SetupMenu(string role)
        {
            menuStripUtama.Items.Clear();
            menuStripUtama.Visible = true; // ini berari setelah kita login dia akan muncul

            //Menu dashboar selalu ada
            ToolStripMenuItem menuDashboard = new ToolStripMenuItem("Dashboard");
            menuDashboard.Click += (s, e) => LoadPage(new UcDashboard());
            menuStripUtama.Items.Add(menuDashboard);

            if (role == "Admin")
            {
                ToolStripMenuItem menuCourier = new ToolStripMenuItem("Courier");
                menuCourier.Click += (s, e) => LoadPage(new UcCourier());

                ToolStripMenuItem menuShipments = new ToolStripMenuItem("Shipments");
                menuShipments.Click += (s, e) => LoadPage(new UcShipments());

                ToolStripMenuItem menuUsers = new ToolStripMenuItem("Users");
                menuUsers.Click += (s, e) => LoadPage(new UcUsers());

                menuStripUtama.Items.Add(menuCourier);
                menuStripUtama.Items.Add(menuShipments);
                menuStripUtama.Items.Add(menuUsers);

            }
            else
            {
                //menu Khusus Users selain admin (Courier / Operator)
                ToolStripMenuItem menuResi = new ToolStripMenuItem("Cek Resi");
                menuResi.Click += (s, e) => LoadPage(new UcCekResi());
                menuStripUtama.Items.Add(menuResi);
            }

            // Menu Logout
            ToolStripMenuItem menuLogout = new ToolStripMenuItem("Logout");// yang "Logout ini nama yang akan di tampilkan menu ya"
            menuLogout.Click += (s, e) =>
            {
                menuStripUtama.Visible = false;
                LoadPage(new UcLogin());
            };
            menuStripUtama.Items.Add(menuLogout);

            // Arahkan langsung ke dashboard setelah login
            LoadPage(new UcDashboard());

        }


    }
}
