namespace formularz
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
            lista = new ListView();
            tnazwa = new TextBox();
            temail = new TextBox();
            thaslo = new TextBox();
            checkBox = new CheckBox();
            bdodaj = new Button();
            busun = new Button();
            lnazwa = new Label();
            lemail = new Label();
            lhaslo = new Label();
            luwaga = new Label();
            SuspendLayout();
            // 
            // lista
            // 
            lista.Location = new Point(425, 61);
            lista.Name = "lista";
            lista.Size = new Size(322, 342);
            lista.TabIndex = 0;
            lista.UseCompatibleStateImageBehavior = false;
            lista.SelectedIndexChanged += lista_SelectedIndexChanged;
            // 
            // tnazwa
            // 
            tnazwa.Location = new Point(118, 79);
            tnazwa.Name = "tnazwa";
            tnazwa.Size = new Size(212, 23);
            tnazwa.TabIndex = 1;
            // 
            // temail
            // 
            temail.Location = new Point(118, 136);
            temail.Name = "temail";
            temail.Size = new Size(212, 23);
            temail.TabIndex = 2;
            // 
            // thaslo
            // 
            thaslo.Location = new Point(118, 192);
            thaslo.Name = "thaslo";
            thaslo.PasswordChar = '*';
            thaslo.Size = new Size(212, 23);
            thaslo.TabIndex = 3;
            // 
            // checkBox
            // 
            checkBox.AutoSize = true;
            checkBox.Location = new Point(118, 250);
            checkBox.Name = "checkBox";
            checkBox.Size = new Size(137, 19);
            checkBox.TabIndex = 4;
            checkBox.Text = "akceptuje  regulamin";
            checkBox.UseVisualStyleBackColor = true;
            // 
            // bdodaj
            // 
            bdodaj.Location = new Point(118, 328);
            bdodaj.Name = "bdodaj";
            bdodaj.Size = new Size(75, 23);
            bdodaj.TabIndex = 5;
            bdodaj.Text = "dodaj";
            bdodaj.UseVisualStyleBackColor = true;
            bdodaj.MouseClick += bdodaj_MouseClick;
            // 
            // busun
            // 
            busun.Location = new Point(255, 328);
            busun.Name = "busun";
            busun.Size = new Size(75, 23);
            busun.TabIndex = 6;
            busun.Text = "usuń";
            busun.UseVisualStyleBackColor = true;
            busun.MouseClick += busun_MouseClick;
            // 
            // lnazwa
            // 
            lnazwa.AutoSize = true;
            lnazwa.Location = new Point(173, 61);
            lnazwa.Name = "lnazwa";
            lnazwa.Size = new Size(109, 15);
            lnazwa.TabIndex = 7;
            lnazwa.Text = "nazwa użytkownika";
            // 
            // lemail
            // 
            lemail.AutoSize = true;
            lemail.Location = new Point(185, 118);
            lemail.Name = "lemail";
            lemail.Size = new Size(72, 15);
            lemail.TabIndex = 8;
            lemail.Text = "adres e-mail";
            // 
            // lhaslo
            // 
            lhaslo.AutoSize = true;
            lhaslo.Location = new Point(198, 174);
            lhaslo.Name = "lhaslo";
            lhaslo.Size = new Size(35, 15);
            lhaslo.TabIndex = 9;
            lhaslo.Text = "hasło";
            // 
            // luwaga
            // 
            luwaga.AutoSize = true;
            luwaga.Location = new Point(118, 288);
            luwaga.Name = "luwaga";
            luwaga.Size = new Size(38, 15);
            luwaga.TabIndex = 10;
            luwaga.Text = "label4";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(luwaga);
            Controls.Add(lhaslo);
            Controls.Add(lemail);
            Controls.Add(lnazwa);
            Controls.Add(busun);
            Controls.Add(bdodaj);
            Controls.Add(checkBox);
            Controls.Add(thaslo);
            Controls.Add(temail);
            Controls.Add(tnazwa);
            Controls.Add(lista);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView lista;
        private TextBox tnazwa;
        private TextBox temail;
        private TextBox thaslo;
        private CheckBox checkBox;
        private Button bdodaj;
        private Button busun;
        private Label lnazwa;
        private Label label2;
        private Label lhaslo;
        private Label lemail;
        private Label luwaga;
    }
}
