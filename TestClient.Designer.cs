namespace TestClient {
    partial class TestClient {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TestClient));
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            button1 = new Button();
            tabPage2 = new TabPage();
            button2 = new Button();
            tabPage3 = new TabPage();
            button4 = new Button();
            textBox2 = new TextBox();
            button3 = new Button();
            tabPage4 = new TabPage();
            button7 = new Button();
            textBox3 = new TextBox();
            button8 = new Button();
            tabPage5 = new TabPage();
            button10 = new Button();
            button9 = new Button();
            textBox4 = new TextBox();
            tabPage6 = new TabPage();
            button5 = new Button();
            label1 = new Label();
            numericUpDown1 = new NumericUpDown();
            tabPage7 = new TabPage();
            button6 = new Button();
            tabPageConfig = new TabPage();
            labelServiceUrl = new Label();
            tbServiceUrl = new TextBox();
            labelDevice_IPAddress = new Label();
            tbDevice_IPAddress = new TextBox();
            labelDevice_ConnectPort = new Label();
            tbDevice_ConnectPort = new TextBox();
            labelDevice_ScanPort = new Label();
            tbDevice_ScanPort = new TextBox();
            labelDevice_ScanHome = new Label();
            tbDevice_ScanHome = new TextBox();
            buttonLoadConfig = new Button();
            buttonSaveConfig = new Button();
            textBox1 = new TextBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            tabPage5.SuspendLayout();
            tabPage6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            tabPage7.SuspendLayout();
            tabPageConfig.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Controls.Add(tabPage6);
            tabControl1.Controls.Add(tabPage7);
            tabControl1.Controls.Add(tabPageConfig);
            tabControl1.Location = new Point(6, 10);
            tabControl1.Margin = new Padding(4, 3, 4, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(551, 457);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(button1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Margin = new Padding(4, 3, 4, 3);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(4, 3, 4, 3);
            tabPage1.Size = new Size(543, 429);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Status";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(7, 7);
            button1.Margin = new Padding(4, 3, 4, 3);
            button1.Name = "button1";
            button1.Size = new Size(88, 29);
            button1.TabIndex = 0;
            button1.Text = "GetStatus";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(button2);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Margin = new Padding(4, 3, 4, 3);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(4, 3, 4, 3);
            tabPage2.Size = new Size(543, 429);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Restart";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(7, 7);
            button2.Margin = new Padding(4, 3, 4, 3);
            button2.Name = "button2";
            button2.Size = new Size(85, 28);
            button2.TabIndex = 0;
            button2.Text = "PostRestart";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(button4);
            tabPage3.Controls.Add(textBox2);
            tabPage3.Controls.Add(button3);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Margin = new Padding(4, 3, 4, 3);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(4, 3, 4, 3);
            tabPage3.Size = new Size(543, 429);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Firmware";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(499, 7);
            button4.Margin = new Padding(4, 3, 4, 3);
            button4.Name = "button4";
            button4.Size = new Size(36, 23);
            button4.TabIndex = 3;
            button4.Text = "...";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(7, 7);
            textBox2.Margin = new Padding(4, 3, 4, 3);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(473, 23);
            textBox2.TabIndex = 2;
            // 
            // button3
            // 
            button3.Location = new Point(7, 37);
            button3.Margin = new Padding(4, 3, 4, 3);
            button3.Name = "button3";
            button3.Size = new Size(131, 28);
            button3.TabIndex = 1;
            button3.Text = "PutFirmware";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(button7);
            tabPage4.Controls.Add(textBox3);
            tabPage4.Controls.Add(button8);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Margin = new Padding(4, 3, 4, 3);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(4, 3, 4, 3);
            tabPage4.Size = new Size(543, 429);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Template";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.Location = new Point(499, 7);
            button7.Margin = new Padding(4, 3, 4, 3);
            button7.Name = "button7";
            button7.Size = new Size(36, 23);
            button7.TabIndex = 6;
            button7.Text = "...";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(7, 7);
            textBox3.Margin = new Padding(4, 3, 4, 3);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(472, 23);
            textBox3.TabIndex = 5;
            textBox3.Text = "./resources/TKN0000.zip";
            // 
            // button8
            // 
            button8.Location = new Point(7, 37);
            button8.Margin = new Padding(4, 3, 4, 3);
            button8.Name = "button8";
            button8.Size = new Size(128, 28);
            button8.TabIndex = 4;
            button8.Text = "PutTemplate";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(button10);
            tabPage5.Controls.Add(button9);
            tabPage5.Controls.Add(textBox4);
            tabPage5.Location = new Point(4, 24);
            tabPage5.Margin = new Padding(4, 3, 4, 3);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(4, 3, 4, 3);
            tabPage5.Size = new Size(543, 429);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Print";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // button10
            // 
            button10.Location = new Point(114, 388);
            button10.Name = "button10";
            button10.Size = new Size(85, 29);
            button10.TabIndex = 3;
            button10.Text = "Load";
            button10.UseVisualStyleBackColor = true;
            button10.Click += button10_Click;
            // 
            // button9
            // 
            button9.Location = new Point(7, 389);
            button9.Margin = new Padding(4, 3, 4, 3);
            button9.Name = "button9";
            button9.Size = new Size(85, 28);
            button9.TabIndex = 2;
            button9.Text = "PostPrint";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(-4, -4);
            textBox4.Margin = new Padding(4, 3, 4, 3);
            textBox4.Multiline = true;
            textBox4.Name = "textBox4";
            textBox4.ScrollBars = ScrollBars.Vertical;
            textBox4.Size = new Size(551, 384);
            textBox4.TabIndex = 0;
            textBox4.Text = resources.GetString("textBox4.Text");
            // 
            // tabPage6
            // 
            tabPage6.Controls.Add(button5);
            tabPage6.Controls.Add(label1);
            tabPage6.Controls.Add(numericUpDown1);
            tabPage6.Location = new Point(4, 24);
            tabPage6.Margin = new Padding(4, 3, 4, 3);
            tabPage6.Name = "tabPage6";
            tabPage6.Padding = new Padding(4, 3, 4, 3);
            tabPage6.Size = new Size(543, 429);
            tabPage6.TabIndex = 5;
            tabPage6.Text = "ConfirmTaken";
            tabPage6.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(7, 37);
            button5.Margin = new Padding(4, 3, 4, 3);
            button5.Name = "button5";
            button5.Size = new Size(124, 28);
            button5.TabIndex = 2;
            button5.Text = "GetConfirmTaken";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 9);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 1;
            label1.Text = "WaitFor";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(65, 7);
            numericUpDown1.Margin = new Padding(4, 3, 4, 3);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(47, 23);
            numericUpDown1.TabIndex = 0;
            numericUpDown1.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // tabPage7
            // 
            tabPage7.Controls.Add(button6);
            tabPage7.Location = new Point(4, 24);
            tabPage7.Margin = new Padding(4, 3, 4, 3);
            tabPage7.Name = "tabPage7";
            tabPage7.Padding = new Padding(4, 3, 4, 3);
            tabPage7.Size = new Size(543, 429);
            tabPage7.TabIndex = 6;
            tabPage7.Text = "Trace";
            tabPage7.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Location = new Point(7, 7);
            button6.Margin = new Padding(4, 3, 4, 3);
            button6.Name = "button6";
            button6.Size = new Size(105, 28);
            button6.TabIndex = 3;
            button6.Text = "GetTrace";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // tabPageConfig
            // 
            tabPageConfig.Controls.Add(labelServiceUrl);
            tabPageConfig.Controls.Add(tbServiceUrl);
            tabPageConfig.Controls.Add(labelDevice_IPAddress);
            tabPageConfig.Controls.Add(tbDevice_IPAddress);
            tabPageConfig.Controls.Add(labelDevice_ConnectPort);
            tabPageConfig.Controls.Add(tbDevice_ConnectPort);
            tabPageConfig.Controls.Add(labelDevice_ScanPort);
            tabPageConfig.Controls.Add(tbDevice_ScanPort);
            tabPageConfig.Controls.Add(labelDevice_ScanHome);
            tabPageConfig.Controls.Add(tbDevice_ScanHome);
            tabPageConfig.Controls.Add(buttonLoadConfig);
            tabPageConfig.Controls.Add(buttonSaveConfig);
            tabPageConfig.Location = new Point(4, 24);
            tabPageConfig.Margin = new Padding(4, 3, 4, 3);
            tabPageConfig.Name = "tabPageConfig";
            tabPageConfig.Padding = new Padding(4, 3, 4, 3);
            tabPageConfig.Size = new Size(543, 429);
            tabPageConfig.TabIndex = 9;
            tabPageConfig.Text = "Config";
            tabPageConfig.UseVisualStyleBackColor = true;
            // 
            // labelServiceUrl
            // 
            labelServiceUrl.AutoSize = true;
            labelServiceUrl.Location = new Point(7, 15);
            labelServiceUrl.Margin = new Padding(4, 0, 4, 0);
            labelServiceUrl.Name = "labelServiceUrl";
            labelServiceUrl.Size = new Size(59, 15);
            labelServiceUrl.TabIndex = 0;
            labelServiceUrl.Text = "ServiceUrl";
            // 
            // tbServiceUrl
            // 
            tbServiceUrl.Location = new Point(152, 12);
            tbServiceUrl.Margin = new Padding(4, 3, 4, 3);
            tbServiceUrl.Name = "tbServiceUrl";
            tbServiceUrl.Size = new Size(373, 23);
            tbServiceUrl.TabIndex = 1;
            // 
            // labelDevice_IPAddress
            // 
            labelDevice_IPAddress.AutoSize = true;
            labelDevice_IPAddress.Location = new Point(7, 47);
            labelDevice_IPAddress.Margin = new Padding(4, 0, 4, 0);
            labelDevice_IPAddress.Name = "labelDevice_IPAddress";
            labelDevice_IPAddress.Size = new Size(98, 15);
            labelDevice_IPAddress.TabIndex = 2;
            labelDevice_IPAddress.Text = "Device_IPAddress";
            // 
            // tbDevice_IPAddress
            // 
            tbDevice_IPAddress.Location = new Point(152, 44);
            tbDevice_IPAddress.Margin = new Padding(4, 3, 4, 3);
            tbDevice_IPAddress.Name = "tbDevice_IPAddress";
            tbDevice_IPAddress.Size = new Size(183, 23);
            tbDevice_IPAddress.TabIndex = 3;
            // 
            // labelDevice_ConnectPort
            // 
            labelDevice_ConnectPort.AutoSize = true;
            labelDevice_ConnectPort.Location = new Point(7, 80);
            labelDevice_ConnectPort.Margin = new Padding(4, 0, 4, 0);
            labelDevice_ConnectPort.Name = "labelDevice_ConnectPort";
            labelDevice_ConnectPort.Size = new Size(114, 15);
            labelDevice_ConnectPort.TabIndex = 4;
            labelDevice_ConnectPort.Text = "Device_ConnectPort";
            // 
            // tbDevice_ConnectPort
            // 
            tbDevice_ConnectPort.Location = new Point(152, 76);
            tbDevice_ConnectPort.Margin = new Padding(4, 3, 4, 3);
            tbDevice_ConnectPort.Name = "tbDevice_ConnectPort";
            tbDevice_ConnectPort.Size = new Size(116, 23);
            tbDevice_ConnectPort.TabIndex = 5;
            // 
            // labelDevice_ScanPort
            // 
            labelDevice_ScanPort.AutoSize = true;
            labelDevice_ScanPort.Location = new Point(7, 112);
            labelDevice_ScanPort.Margin = new Padding(4, 0, 4, 0);
            labelDevice_ScanPort.Name = "labelDevice_ScanPort";
            labelDevice_ScanPort.Size = new Size(94, 15);
            labelDevice_ScanPort.TabIndex = 6;
            labelDevice_ScanPort.Text = "Device_ScanPort";
            // 
            // tbDevice_ScanPort
            // 
            tbDevice_ScanPort.Location = new Point(152, 108);
            tbDevice_ScanPort.Margin = new Padding(4, 3, 4, 3);
            tbDevice_ScanPort.Name = "tbDevice_ScanPort";
            tbDevice_ScanPort.Size = new Size(116, 23);
            tbDevice_ScanPort.TabIndex = 7;
            // 
            // labelDevice_ScanHome
            // 
            labelDevice_ScanHome.AutoSize = true;
            labelDevice_ScanHome.Location = new Point(7, 144);
            labelDevice_ScanHome.Margin = new Padding(4, 0, 4, 0);
            labelDevice_ScanHome.Name = "labelDevice_ScanHome";
            labelDevice_ScanHome.Size = new Size(105, 15);
            labelDevice_ScanHome.TabIndex = 8;
            labelDevice_ScanHome.Text = "Device_ScanHome";
            // 
            // tbDevice_ScanHome
            // 
            tbDevice_ScanHome.Location = new Point(152, 141);
            tbDevice_ScanHome.Margin = new Padding(4, 3, 4, 3);
            tbDevice_ScanHome.Name = "tbDevice_ScanHome";
            tbDevice_ScanHome.Size = new Size(183, 23);
            tbDevice_ScanHome.TabIndex = 9;
            // 
            // buttonLoadConfig
            // 
            buttonLoadConfig.Location = new Point(7, 177);
            buttonLoadConfig.Margin = new Padding(4, 3, 4, 3);
            buttonLoadConfig.Name = "buttonLoadConfig";
            buttonLoadConfig.Size = new Size(117, 28);
            buttonLoadConfig.TabIndex = 12;
            buttonLoadConfig.Text = "Load";
            buttonLoadConfig.UseVisualStyleBackColor = true;
            buttonLoadConfig.Click += buttonLoadConfig_Click;
            // 
            // buttonSaveConfig
            // 
            buttonSaveConfig.Location = new Point(152, 177);
            buttonSaveConfig.Margin = new Padding(4, 3, 4, 3);
            buttonSaveConfig.Name = "buttonSaveConfig";
            buttonSaveConfig.Size = new Size(117, 28);
            buttonSaveConfig.TabIndex = 13;
            buttonSaveConfig.Text = "Save";
            buttonSaveConfig.UseVisualStyleBackColor = true;
            buttonSaveConfig.Click += buttonSaveConfig_Click;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox1.Location = new Point(559, 14);
            textBox1.Margin = new Padding(4, 3, 4, 3);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ScrollBars = ScrollBars.Vertical;
            textBox1.Size = new Size(552, 453);
            textBox1.TabIndex = 1;
            // 
            // TestClient
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1126, 481);
            Controls.Add(textBox1);
            Controls.Add(tabControl1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "TestClient";
            Text = "TestClient";
            Load += TestClient_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            tabPage6.ResumeLayout(false);
            tabPage6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            tabPage7.ResumeLayout(false);
            tabPageConfig.ResumeLayout(false);
            tabPageConfig.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.TabPage tabPage7;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.TabPage tabPageConfig;
        private System.Windows.Forms.Label labelServiceUrl;
        private System.Windows.Forms.TextBox tbServiceUrl;
        private System.Windows.Forms.Label labelDevice_IPAddress;
        private System.Windows.Forms.TextBox tbDevice_IPAddress;
        private System.Windows.Forms.Label labelDevice_ConnectPort;
        private System.Windows.Forms.TextBox tbDevice_ConnectPort;
        private System.Windows.Forms.Label labelDevice_ScanPort;
        private System.Windows.Forms.TextBox tbDevice_ScanPort;
        private System.Windows.Forms.Label labelDevice_ScanHome;
        private System.Windows.Forms.TextBox tbDevice_ScanHome;
        private System.Windows.Forms.Button buttonLoadConfig;
        private System.Windows.Forms.Button buttonSaveConfig;
        private Button button10;
    }
}