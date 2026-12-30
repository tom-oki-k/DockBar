namespace DockBar
{
    partial class Form1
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            labCpu = new LinkLabel();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(labCpu);
            flowLayoutPanel1.Location = new Point(-1, 1);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1290, 24);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // labCpu
            // 
            labCpu.ActiveLinkColor = SystemColors.Highlight;
            labCpu.AutoSize = true;
            labCpu.ForeColor = SystemColors.WindowText;
            labCpu.LinkBehavior = LinkBehavior.HoverUnderline;
            labCpu.LinkColor = SystemColors.HighlightText;
            labCpu.Location = new Point(3, 0);
            labCpu.Name = "labCpu";
            labCpu.Size = new Size(79, 20);
            labCpu.TabIndex = 0;
            labCpu.TabStop = true;
            labCpu.Text = "CPU: 100%";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(1294, 40);
            Controls.Add(flowLayoutPanel1);
            Name = "Form1";
            Text = "Form1";
            TransparencyKey = SystemColors.Desktop;
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private LinkLabel labCpu;
    }
}
