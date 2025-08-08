namespace moneycoin
{
    partial class Form1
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
            this.turkishmoney = new System.Windows.Forms.Label();
            this.euromoney = new System.Windows.Forms.Label();
            this.abddolar = new System.Windows.Forms.Label();
            this.showbutton = new System.Windows.Forms.Button();
            this.date = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // turkishmoney
            // 
            this.turkishmoney.AutoSize = true;
            this.turkishmoney.Location = new System.Drawing.Point(192, 47);
            this.turkishmoney.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.turkishmoney.Name = "turkishmoney";
            this.turkishmoney.Size = new System.Drawing.Size(135, 24);
            this.turkishmoney.TabIndex = 0;
            this.turkishmoney.Text = "Turksih money";
            // 
            // euromoney
            // 
            this.euromoney.AutoSize = true;
            this.euromoney.Location = new System.Drawing.Point(192, 100);
            this.euromoney.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.euromoney.Name = "euromoney";
            this.euromoney.Size = new System.Drawing.Size(49, 24);
            this.euromoney.TabIndex = 1;
            this.euromoney.Text = "euro";
            // 
            // abddolar
            // 
            this.abddolar.AutoSize = true;
            this.abddolar.Location = new System.Drawing.Point(192, 155);
            this.abddolar.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.abddolar.Name = "abddolar";
            this.abddolar.Size = new System.Drawing.Size(63, 24);
            this.abddolar.TabIndex = 2;
            this.abddolar.Text = "Dolars";
            // 
            // showbutton
            // 
            this.showbutton.Location = new System.Drawing.Point(196, 195);
            this.showbutton.Name = "showbutton";
            this.showbutton.Size = new System.Drawing.Size(174, 76);
            this.showbutton.TabIndex = 3;
            this.showbutton.Text = "showbutton";
            this.showbutton.UseVisualStyleBackColor = true;
            this.showbutton.Click += new System.EventHandler(this.showbutton_Click);
            // 
            // date
            // 
            this.date.AutoSize = true;
            this.date.Location = new System.Drawing.Point(560, 9);
            this.date.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.date.Name = "date";
            this.date.Size = new System.Drawing.Size(48, 24);
            this.date.TabIndex = 4;
            this.date.Text = "Date";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(623, 413);
            this.Controls.Add(this.date);
            this.Controls.Add(this.showbutton);
            this.Controls.Add(this.abddolar);
            this.Controls.Add(this.euromoney);
            this.Controls.Add(this.turkishmoney);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label turkishmoney;
        private System.Windows.Forms.Label euromoney;
        private System.Windows.Forms.Label abddolar;
        private System.Windows.Forms.Button showbutton;
        private System.Windows.Forms.Label date;
    }
}

