using System;
using System.Windows.Forms;

namespace InsertionSort
{
    public partial class MainForm : Form
    {
        private Random random = new Random();

        public MainForm()
        {
            InitializeComponent();
            txtSize.Focus();

        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            int size;
            if (!int.TryParse(txtSize.Text, out size) || size <= 0)
            {
                MessageBox.Show("Ingresa un número válido mayor a 0",
                     "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int[] array = new int[size];
            for (int i = 0; i < size; i++)
                array[i] = random.Next(0, 101);

            txtOriginal.Text = string.Join(", ", array);

            Order.InsertSort(array);

            txtSorted.Text = string.Join(", ", array);

            txtSize.Clear();
            txtSize.Focus();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }

    }
}

