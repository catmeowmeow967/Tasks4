namespace TasksApp4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button buttonRun;
        private System.Windows.Forms.TextBox textBoxOutput;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buttonRun = new System.Windows.Forms.Button();
            this.textBoxOutput = new System.Windows.Forms.TextBox();
            this.SuspendLayout();

            this.buttonRun.Location = new System.Drawing.Point(12, 12);
            this.buttonRun.Name = "buttonRun";
            this.buttonRun.Size = new System.Drawing.Size(150, 40);
            this.buttonRun.Text = "Запустить";
            this.buttonRun.Click += new System.EventHandler(this.buttonRun_Click);

            this.textBoxOutput.Location = new System.Drawing.Point(12, 60);
            this.textBoxOutput.Multiline = true;
            this.textBoxOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxOutput.Size = new System.Drawing.Size(500, 350);

            this.ClientSize = new System.Drawing.Size(530, 430);
            this.Controls.Add(this.buttonRun);
            this.Controls.Add(this.textBoxOutput);
            this.Text = "TasksApp4";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}