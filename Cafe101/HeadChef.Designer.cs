namespace Cafe101
{
    partial class HeadChef
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // HeadChef
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1097, 649);
            this.Name = "HeadChef";
            this.Text = "Café 101 — Kitchen Display";
            this.Load += new System.EventHandler(this.HeadChef_Load);
            this.ResumeLayout(false);

        }
    }
}
