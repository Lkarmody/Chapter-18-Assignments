namespace CustomerInvoices
{
    partial class frmCustomerInvoices
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lvInvoices = new ListView();
            Customer = new ColumnHeader();
            InvoiceID = new ColumnHeader();
            InvoiceDate = new ColumnHeader();
            InvoiceTotal = new ColumnHeader();
            SuspendLayout();
            // 
            // lvInvoices
            // 
            lvInvoices.Columns.AddRange(new ColumnHeader[] { Customer, InvoiceID, InvoiceDate, InvoiceTotal });
            lvInvoices.Location = new Point(35, 12);
            lvInvoices.Name = "lvInvoices";
            lvInvoices.Size = new Size(700, 560);
            lvInvoices.TabIndex = 0;
            lvInvoices.UseCompatibleStateImageBehavior = false;
            lvInvoices.View = View.Details;
            // 
            // Customer
            // 
            Customer.Tag = "";
            Customer.Text = "Customer";
            Customer.Width = 250;
            // 
            // InvoiceID
            // 
            InvoiceID.Text = "Invoice ID";
            InvoiceID.Width = 150;
            // 
            // InvoiceDate
            // 
            InvoiceDate.Text = "Invoice Date";
            InvoiceDate.Width = 150;
            // 
            // InvoiceTotal
            // 
            InvoiceTotal.Text = "Invoice Total";
            InvoiceTotal.Width = 150;
            // 
            // frmCustomerInvoices
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(772, 584);
            Controls.Add(lvInvoices);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5, 6, 5, 6);
            Name = "frmCustomerInvoices";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer Invoices By Invoice Total";
            Load += frmCustomerInvoices_Load;
            ResumeLayout(false);

        }

        #endregion

        private ListView lvInvoices;
        private ColumnHeader Customer;
        private ColumnHeader InvoiceID;
        private ColumnHeader InvoiceDate;
        private ColumnHeader InvoiceTotal;
    }
}

