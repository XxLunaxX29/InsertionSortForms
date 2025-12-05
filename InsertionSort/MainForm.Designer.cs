using System.Drawing;
using System.Windows.Forms;

namespace InsertionSort
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtSize;
        private Button btnGenerate;
        private TextBox txtOriginal;
        private TextBox txtSorted;
        private Label lblSize;
        private Label lblOriginal;
        private Label lblSorted;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtSize = new TextBox();
            btnGenerate = new Button();
            txtOriginal = new TextBox();
            txtSorted = new TextBox();
            lblSize = new Label();
            lblOriginal = new Label();
            lblSorted = new Label();
            SuspendLayout();
            // 
            // txtSize
            // 
            txtSize.Location = new Point(185, 21);
            txtSize.Name = "txtSize";
            txtSize.Size = new Size(120, 27);
            txtSize.TabIndex = 0;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(441, 20);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(144, 28);
            btnGenerate.TabIndex = 1;
            btnGenerate.Text = "Generar y Ordenar";
            btnGenerate.Click += btnGenerate_Click;
            // 
            // txtOriginal
            // 
            txtOriginal.Location = new Point(20, 90);
            txtOriginal.Multiline = true;
            txtOriginal.Name = "txtOriginal";
            txtOriginal.Size = new Size(675, 100);
            txtOriginal.TabIndex = 2;
            // 
            // txtSorted
            // 
            txtSorted.Location = new Point(20, 236);
            txtSorted.Multiline = true;
            txtSorted.Name = "txtSorted";
            txtSorted.Size = new Size(675, 100);
            txtSorted.TabIndex = 3;
            // 
            // lblSize
            // 
            lblSize.Location = new Point(20, 20);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(149, 23);
            lblSize.TabIndex = 4;
            lblSize.Text = "Tamaño del arreglo:";
            // 
            // lblOriginal
            // 
            lblOriginal.Location = new Point(20, 70);
            lblOriginal.Name = "lblOriginal";
            lblOriginal.Size = new Size(100, 23);
            lblOriginal.TabIndex = 5;
            lblOriginal.Text = "Arreglo original:";
            // 
            // lblSorted
            // 
            lblSorted.Location = new Point(20, 210);
            lblSorted.Name = "lblSorted";
            lblSorted.Size = new Size(100, 23);
            lblSorted.TabIndex = 6;
            lblSorted.Text = "Arreglo ordenado:";
            // 
            // MainForm
            // 
            ClientSize = new Size(1037, 637);
            Controls.Add(txtSize);
            Controls.Add(btnGenerate);
            Controls.Add(txtOriginal);
            Controls.Add(txtSorted);
            Controls.Add(lblSize);
            Controls.Add(lblOriginal);
            Controls.Add(lblSorted);
            Name = "MainForm";
            Text = "InsertSort Demo";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
