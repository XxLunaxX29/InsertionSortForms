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
            txtSwapsCount = new TextBox();
            txtComparisonCount = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtTime = new TextBox();
            label3 = new Label();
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
            lblOriginal.Size = new Size(129, 23);
            lblOriginal.TabIndex = 5;
            lblOriginal.Text = "Arreglo original:";
            // 
            // lblSorted
            // 
            lblSorted.Location = new Point(20, 210);
            lblSorted.Name = "lblSorted";
            lblSorted.Size = new Size(149, 23);
            lblSorted.TabIndex = 6;
            lblSorted.Text = "Arreglo ordenado:";
            // 
            // txtSwapsCount
            // 
            txtSwapsCount.Location = new Point(20, 365);
            txtSwapsCount.Multiline = true;
            txtSwapsCount.Name = "txtSwapsCount";
            txtSwapsCount.Size = new Size(176, 68);
            txtSwapsCount.TabIndex = 7;
            // 
            // txtComparisonCount
            // 
            txtComparisonCount.Location = new Point(226, 365);
            txtComparisonCount.Multiline = true;
            txtComparisonCount.Name = "txtComparisonCount";
            txtComparisonCount.Size = new Size(176, 68);
            txtComparisonCount.TabIndex = 8;
            // 
            // label1
            // 
            label1.Location = new Point(226, 339);
            label1.Name = "label1";
            label1.Size = new Size(149, 23);
            label1.TabIndex = 9;
            label1.Text = "Comparaciones";
            // 
            // label2
            // 
            label2.Location = new Point(20, 339);
            label2.Name = "label2";
            label2.Size = new Size(149, 23);
            label2.TabIndex = 10;
            label2.Text = "Intercambios";
            // 
            // txtTime
            // 
            txtTime.Location = new Point(441, 365);
            txtTime.Multiline = true;
            txtTime.Name = "txtTime";
            txtTime.Size = new Size(176, 68);
            txtTime.TabIndex = 11;
            // 
            // label3
            // 
            label3.Location = new Point(441, 339);
            label3.Name = "label3";
            label3.Size = new Size(149, 23);
            label3.TabIndex = 12;
            label3.Text = "Tiempo";
            // 
            // MainForm
            // 
            ClientSize = new Size(1037, 637);
            Controls.Add(label3);
            Controls.Add(txtTime);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtComparisonCount);
            Controls.Add(txtSwapsCount);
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
        private TextBox txtSwapsCount;
        private TextBox txtComparisonCount;
        private Label label1;
        private Label label2;
        private TextBox txtTime;
        private Label label3;
    }
}
