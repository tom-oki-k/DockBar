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
            labRam = new LinkLabel();
            labGpu = new LinkLabel();
            labNet = new LinkLabel();
            labBt = new LinkLabel();
            linkLabel1 = new LinkLabel();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(labCpu);
            flowLayoutPanel1.Controls.Add(labRam);
            flowLayoutPanel1.Controls.Add(labGpu);
            flowLayoutPanel1.Controls.Add(labNet);
            flowLayoutPanel1.Controls.Add(labBt);
            flowLayoutPanel1.Controls.Add(linkLabel1);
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
            // labRam
            // 
            labRam.ActiveLinkColor = SystemColors.Highlight;
            labRam.AutoSize = true;
            labRam.ForeColor = SystemColors.WindowText;
            labRam.LinkBehavior = LinkBehavior.HoverUnderline;
            labRam.LinkColor = SystemColors.HighlightText;
            labRam.Location = new Point(88, 0);
            labRam.Name = "labRam";
            labRam.Size = new Size(84, 20);
            labRam.TabIndex = 1;
            labRam.TabStop = true;
            labRam.Text = "RAM: 100%";
            labRam.TextAlign = ContentAlignment.TopCenter;
            labRam.LinkClicked += linkLabel1_LinkClicked;
            // 
            // labGpu
            // 
            labGpu.ActiveLinkColor = SystemColors.Highlight;
            labGpu.AutoSize = true;
            labGpu.ForeColor = SystemColors.WindowText;
            labGpu.LinkBehavior = LinkBehavior.HoverUnderline;
            labGpu.LinkColor = SystemColors.HighlightText;
            labGpu.Location = new Point(178, 0);
            labGpu.Name = "labGpu";
            labGpu.Size = new Size(80, 20);
            labGpu.TabIndex = 2;
            labGpu.TabStop = true;
            labGpu.Text = "GPU: 100%";
            labGpu.LinkClicked += linkLabel2_LinkClicked;
            // 
            // labNet
            // 
            labNet.ActiveLinkColor = SystemColors.Highlight;
            labNet.ForeColor = SystemColors.WindowText;
            labNet.LinkBehavior = LinkBehavior.HoverUnderline;
            labNet.LinkColor = SystemColors.HighlightText;
            labNet.Location = new Point(264, 0);
            labNet.Name = "labNet";
            labNet.Size = new Size(120, 20);
            labNet.TabIndex = 3;
            labNet.TabStop = true;
            labNet.Text = "Wi-Fi: SSID";
            // 
            // labBt
            // 
            labBt.ActiveLinkColor = SystemColors.Highlight;
            labBt.ForeColor = SystemColors.WindowText;
            labBt.LinkBehavior = LinkBehavior.HoverUnderline;
            labBt.LinkColor = SystemColors.HighlightText;
            labBt.Location = new Point(390, 0);
            labBt.Name = "labBt";
            labBt.Size = new Size(175, 20);
            labBt.TabIndex = 4;
            labBt.TabStop = true;
            labBt.Text = "Bluetooth: ";
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = SystemColors.Highlight;
            linkLabel1.ForeColor = SystemColors.WindowText;
            linkLabel1.LinkBehavior = LinkBehavior.HoverUnderline;
            linkLabel1.LinkColor = SystemColors.HighlightText;
            linkLabel1.Location = new Point(571, 0);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(175, 20);
            linkLabel1.TabIndex = 5;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Bluetooth: ";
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
            TransparencyKey = Color.Transparent;
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private LinkLabel labCpu;
        private LinkLabel labRam;
        private LinkLabel labGpu;
        private LinkLabel labNet;
        private LinkLabel labBt;
        private LinkLabel linkLabel1;
    }
}
