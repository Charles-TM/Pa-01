namespace Kanaban501app
{
    partial class MainKanbanView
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
            this.ToDoBox1 = new System.Windows.Forms.ListBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.InProgressBox2 = new System.Windows.Forms.ListBox();
            this.CompletedBox3 = new System.Windows.Forms.ListBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ToDoBox1
            // 
            this.ToDoBox1.FormattingEnabled = true;
            this.ToDoBox1.Location = new System.Drawing.Point(12, 12);
            this.ToDoBox1.Name = "ToDoBox1";
            this.ToDoBox1.Size = new System.Drawing.Size(249, 355);
            this.ToDoBox1.TabIndex = 0;
            // 
            // InProgressBox2
            // 
            this.InProgressBox2.FormattingEnabled = true;
            this.InProgressBox2.Location = new System.Drawing.Point(312, 12);
            this.InProgressBox2.Name = "InProgressBox2";
            this.InProgressBox2.Size = new System.Drawing.Size(214, 355);
            this.InProgressBox2.TabIndex = 1;
            // 
            // CompletedBox3
            // 
            this.CompletedBox3.FormattingEnabled = true;
            this.CompletedBox3.Location = new System.Drawing.Point(628, 12);
            this.CompletedBox3.Name = "CompletedBox3";
            this.CompletedBox3.Size = new System.Drawing.Size(160, 355);
            this.CompletedBox3.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 395);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "Add";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(186, 395);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 4;
            this.button2.Text = "Edit";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // MainKanbanView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.CompletedBox3);
            this.Controls.Add(this.InProgressBox2);
            this.Controls.Add(this.ToDoBox1);
            this.Name = "MainKanbanView";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.ListBox ToDoBox1;
        private System.Windows.Forms.ListBox InProgressBox2;
        private System.Windows.Forms.ListBox CompletedBox3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}

