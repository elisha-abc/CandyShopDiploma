namespace CandyShop
{
    partial class DeletedProductsForm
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
            dgvDeletedProducts = new DataGridView();
            btnRestore = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDeletedProducts).BeginInit();
            SuspendLayout();
            // 
            // dgvDeletedProducts
            // 
            dgvDeletedProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDeletedProducts.Location = new Point(6, 68);
            dgvDeletedProducts.Name = "dgvDeletedProducts";
            dgvDeletedProducts.Size = new Size(783, 374);
            dgvDeletedProducts.TabIndex = 0;
            dgvDeletedProducts.CellClick += dgvDeletedProducts_CellClick;
            // 
            // btnRestore
            // 
            btnRestore.Location = new Point(12, 12);
            btnRestore.Name = "btnRestore";
            btnRestore.Size = new Size(208, 44);
            btnRestore.TabIndex = 1;
            btnRestore.Text = "Восстановить";
            btnRestore.UseVisualStyleBackColor = true;
            btnRestore.Click += btnRestore_Click;
            // 
            // DeletedProductsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRestore);
            Controls.Add(dgvDeletedProducts);
            Name = "DeletedProductsForm";
            Text = "Восстоновление товара";
            Load += DeletedProductsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDeletedProducts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvDeletedProducts;
        private Button btnRestore;
    }
}