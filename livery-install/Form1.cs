namespace livery_install
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    textBox1.Text = dialog.SelectedPath;
                    LoadLiveries(dialog.SelectedPath);
                }
            }
        }

        private void LoadLiveries(string communityPath)
        {
            var dirs = Directory.GetDirectories(communityPath);

            var list = dirs.Select(dir => new
            {
                Name = Path.GetFileName(dir),
                Path = dir,
            }).ToList();

            dataGridView1.DataSource = list;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
        }
    }
}
