namespace Kanaban501app
{
    partial class AddEdit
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
            this.ActivityNameBox1 = new System.Windows.Forms.TextBox();
            this.ResourcesNameBox2 = new System.Windows.Forms.TextBox();
            this.statusComboBox1 = new System.Windows.Forms.ComboBox();
            this.dateTimePicker3 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.CancelButton1 = new System.Windows.Forms.Button();
            this.OkButton2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ActivityNameBox1
            // 
            this.ActivityNameBox1.Location = new System.Drawing.Point(113, 12);
            this.ActivityNameBox1.Multiline = true;
            this.ActivityNameBox1.Name = "ActivityNameBox1";
            this.ActivityNameBox1.Size = new System.Drawing.Size(100, 20);
            this.ActivityNameBox1.TabIndex = 0;
            // 
            // ResourcesNameBox2
            // 
            this.ResourcesNameBox2.Location = new System.Drawing.Point(113, 39);
            this.ResourcesNameBox2.Multiline = true;
            this.ResourcesNameBox2.Name = "ResourcesNameBox2";
            this.ResourcesNameBox2.Size = new System.Drawing.Size(100, 20);
            this.ResourcesNameBox2.TabIndex = 1;
            // 
            // statusComboBox1
            // 
            this.statusComboBox1.FormattingEnabled = true;
            this.statusComboBox1.Location = new System.Drawing.Point(319, 39);
            this.statusComboBox1.Name = "statusComboBox1";
            this.statusComboBox1.Size = new System.Drawing.Size(102, 21);
            this.statusComboBox1.TabIndex = 4;
            // 
            // dateTimePicker3
            // 
            this.dateTimePicker3.Location = new System.Drawing.Point(113, 65);
            this.dateTimePicker3.Name = "dateTimePicker3";
            this.dateTimePicker3.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker3.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Activity";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Resources";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 68);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Complete By";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(316, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Status";
            // 
            // CancelButton1
            // 
            this.CancelButton1.Location = new System.Drawing.Point(12, 108);
            this.CancelButton1.Name = "CancelButton1";
            this.CancelButton1.Size = new System.Drawing.Size(75, 23);
            this.CancelButton1.TabIndex = 10;
            this.CancelButton1.Text = "Cancel";
            this.CancelButton1.UseVisualStyleBackColor = true;
            this.CancelButton1.Click += new System.EventHandler(this.button1_Click);
            // 
            // OkButton2
            // 
            this.OkButton2.Location = new System.Drawing.Point(346, 108);
            this.OkButton2.Name = "OkButton2";
            this.OkButton2.Size = new System.Drawing.Size(75, 23);
            this.OkButton2.TabIndex = 11;
            this.OkButton2.Text = "Ok";
            this.OkButton2.UseVisualStyleBackColor = true;
            this.OkButton2.Click += new System.EventHandler(this.button2_Click);
            // 
            // AddEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.OkButton2);
            this.Controls.Add(this.CancelButton1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dateTimePicker3);
            this.Controls.Add(this.statusComboBox1);
            this.Controls.Add(this.ResourcesNameBox2);
            this.Controls.Add(this.ActivityNameBox1);
            this.Name = "AddEdit";
            this.Text = "AddEdit";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox ActivityNameBox1;
        private System.Windows.Forms.TextBox ResourcesNameBox2;
        private System.Windows.Forms.ComboBox statusComboBox1;
        private System.Windows.Forms.DateTimePicker dateTimePicker3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button CancelButton1;
        private System.Windows.Forms.Button OkButton2;
    }
}