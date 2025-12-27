namespace shifohona
{
    public class AppointmentsForm : System.Windows.Forms.Form
    {
        /// <summary>
        /// Kerakli dizayner o'zgaruvchilari
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Tozalash (dispose)
        /// </summary>
        /// <param name="disposing">true agar managed resurslar tozalansin; false bo‘lsa faqat unmanaged</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // AppointmentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Name = "AppointmentsForm";
            this.Text = "📅 Qabul (Appointments)";
            this.ResumeLayout(false);
        }

        #endregion
    }
}
