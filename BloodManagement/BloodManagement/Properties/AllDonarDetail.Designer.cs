namespace BloodManagement.Properties
{
    partial class AllDonarDetail
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AllDonarDetail));
            label1 = new Label();
            dataGridView1 = new DataGridView();
            btnprint = new Button();
            btnclose = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(265, 19);
            label1.Name = "label1";
            label1.Size = new Size(139, 21);
            label1.TabIndex = 0;
            label1.Text = "All Donar Details";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 56);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(800, 308);
            dataGridView1.TabIndex = 1;
            // 
            // btnprint
            // 
            btnprint.BackColor = Color.FromArgb(255, 255, 128);
            btnprint.ForeColor = SystemColors.ActiveCaptionText;
            btnprint.Image = Resources.print;
            btnprint.Location = new Point(12, 407);
            btnprint.Name = "btnprint";
            btnprint.Size = new Size(85, 31);
            btnprint.TabIndex = 2;
            btnprint.Text = "Print";
            btnprint.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnprint.UseVisualStyleBackColor = false;
            // 
            // btnclose
            // 
            btnclose.BackColor = Color.FromArgb(255, 255, 128);
            btnclose.FlatStyle = FlatStyle.Popup;
            btnclose.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnclose.ForeColor = Color.Black;
            btnclose.Image = (Image)resources.GetObject("btnclose.Image");
            btnclose.Location = new Point(550, 407);
            btnclose.Name = "btnclose";
            btnclose.Size = new Size(92, 31);
            btnclose.TabIndex = 52;
            btnclose.Text = "close";
            btnclose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnclose.UseVisualStyleBackColor = false;
            btnclose.Click += btnclose_Click;
            // 
            // AllDonarDetail
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Resources.all_page_background_image;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnclose);
            Controls.Add(btnprint);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AllDonarDetail";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AllDonarDetail";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dataGridView1;
        private Button btnprint;
        private Button btnclose;
    }
}