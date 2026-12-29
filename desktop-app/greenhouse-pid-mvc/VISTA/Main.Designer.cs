namespace VISTA
{
    partial class Main
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.bunifuCardsBoton = new Bunifu.Framework.UI.BunifuCards();
            this.bunifuTileButton1 = new Bunifu.Framework.UI.BunifuTileButton();
            this.bunifuTileButtonLuminosidad = new Bunifu.Framework.UI.BunifuTileButton();
            this.bunifuTileButtonConnect = new Bunifu.Framework.UI.BunifuTileButton();
            this.bunifuTileButtonHumedad = new Bunifu.Framework.UI.BunifuTileButton();
            this.bunifuTileButtonTemp = new Bunifu.Framework.UI.BunifuTileButton();
            this.bunifuCardsFecha = new Bunifu.Framework.UI.BunifuCards();
            this.bunifuLabel1 = new Bunifu.UI.WinForms.BunifuLabel();
            this.bunifuLabelDia = new Bunifu.UI.WinForms.BunifuLabel();
            this.bunifuLabelHora = new Bunifu.UI.WinForms.BunifuLabel();
            this.bunifuLabelFecha = new Bunifu.UI.WinForms.BunifuLabel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.bunifuPanel1 = new Bunifu.UI.WinForms.BunifuPanel();
            this.bunifuCardsBoton.SuspendLayout();
            this.bunifuCardsFecha.SuspendLayout();
            this.SuspendLayout();
            // 
            // bunifuCardsBoton
            // 
            this.bunifuCardsBoton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(61)))), ((int)(((byte)(57)))));
            this.bunifuCardsBoton.BorderRadius = 5;
            this.bunifuCardsBoton.BottomSahddow = true;
            this.bunifuCardsBoton.color = System.Drawing.Color.White;
            this.bunifuCardsBoton.Controls.Add(this.bunifuTileButton1);
            this.bunifuCardsBoton.Controls.Add(this.bunifuTileButtonLuminosidad);
            this.bunifuCardsBoton.Controls.Add(this.bunifuTileButtonConnect);
            this.bunifuCardsBoton.Controls.Add(this.bunifuTileButtonHumedad);
            this.bunifuCardsBoton.Controls.Add(this.bunifuTileButtonTemp);
            this.bunifuCardsBoton.LeftSahddow = false;
            this.bunifuCardsBoton.Location = new System.Drawing.Point(4, 2);
            this.bunifuCardsBoton.Margin = new System.Windows.Forms.Padding(4);
            this.bunifuCardsBoton.Name = "bunifuCardsBoton";
            this.bunifuCardsBoton.RightSahddow = true;
            this.bunifuCardsBoton.ShadowDepth = 20;
            this.bunifuCardsBoton.Size = new System.Drawing.Size(229, 772);
            this.bunifuCardsBoton.TabIndex = 0;
            // 
            // bunifuTileButton1
            // 
            this.bunifuTileButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(197)))), ((int)(((byte)(185)))));
            this.bunifuTileButton1.color = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(197)))), ((int)(((byte)(185)))));
            this.bunifuTileButton1.colorActive = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(242)))));
            this.bunifuTileButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bunifuTileButton1.Font = new System.Drawing.Font("Cascadia Code", 9F, System.Drawing.FontStyle.Bold);
            this.bunifuTileButton1.ForeColor = System.Drawing.Color.Black;
            this.bunifuTileButton1.Image = ((System.Drawing.Image)(resources.GetObject("bunifuTileButton1.Image")));
            this.bunifuTileButton1.ImagePosition = 12;
            this.bunifuTileButton1.ImageZoom = 38;
            this.bunifuTileButton1.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.bunifuTileButton1.LabelPosition = 26;
            this.bunifuTileButton1.LabelText = "AYUDA";
            this.bunifuTileButton1.Location = new System.Drawing.Point(17, 625);
            this.bunifuTileButton1.Margin = new System.Windows.Forms.Padding(7, 5, 7, 5);
            this.bunifuTileButton1.Name = "bunifuTileButton1";
            this.bunifuTileButton1.Size = new System.Drawing.Size(195, 120);
            this.bunifuTileButton1.TabIndex = 6;
            this.bunifuTileButton1.Click += new System.EventHandler(this.bunifuTileButton1_Click_2);
            // 
            // bunifuTileButtonLuminosidad
            // 
            this.bunifuTileButtonLuminosidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(197)))), ((int)(((byte)(185)))));
            this.bunifuTileButtonLuminosidad.color = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(197)))), ((int)(((byte)(185)))));
            this.bunifuTileButtonLuminosidad.colorActive = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(242)))));
            this.bunifuTileButtonLuminosidad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bunifuTileButtonLuminosidad.Font = new System.Drawing.Font("Cascadia Code", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuTileButtonLuminosidad.ForeColor = System.Drawing.Color.Black;
            this.bunifuTileButtonLuminosidad.Image = ((System.Drawing.Image)(resources.GetObject("bunifuTileButtonLuminosidad.Image")));
            this.bunifuTileButtonLuminosidad.ImagePosition = 15;
            this.bunifuTileButtonLuminosidad.ImageZoom = 50;
            this.bunifuTileButtonLuminosidad.LabelPosition = 32;
            this.bunifuTileButtonLuminosidad.LabelText = "Luminosidad";
            this.bunifuTileButtonLuminosidad.Location = new System.Drawing.Point(17, 337);
            this.bunifuTileButtonLuminosidad.Margin = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.bunifuTileButtonLuminosidad.Name = "bunifuTileButtonLuminosidad";
            this.bunifuTileButtonLuminosidad.Size = new System.Drawing.Size(195, 148);
            this.bunifuTileButtonLuminosidad.TabIndex = 5;
            this.bunifuTileButtonLuminosidad.Click += new System.EventHandler(this.bunifuTileButtonLuminosidad_Click);
            // 
            // bunifuTileButtonConnect
            // 
            this.bunifuTileButtonConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(197)))), ((int)(((byte)(185)))));
            this.bunifuTileButtonConnect.color = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(197)))), ((int)(((byte)(185)))));
            this.bunifuTileButtonConnect.colorActive = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(242)))));
            this.bunifuTileButtonConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bunifuTileButtonConnect.Font = new System.Drawing.Font("Cascadia Code", 9F, System.Drawing.FontStyle.Bold);
            this.bunifuTileButtonConnect.ForeColor = System.Drawing.Color.Black;
            this.bunifuTileButtonConnect.Image = ((System.Drawing.Image)(resources.GetObject("bunifuTileButtonConnect.Image")));
            this.bunifuTileButtonConnect.ImagePosition = 12;
            this.bunifuTileButtonConnect.ImageZoom = 38;
            this.bunifuTileButtonConnect.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.bunifuTileButtonConnect.LabelPosition = 26;
            this.bunifuTileButtonConnect.LabelText = "Conectar Servidor";
            this.bunifuTileButtonConnect.Location = new System.Drawing.Point(17, 496);
            this.bunifuTileButtonConnect.Margin = new System.Windows.Forms.Padding(7, 5, 7, 5);
            this.bunifuTileButtonConnect.Name = "bunifuTileButtonConnect";
            this.bunifuTileButtonConnect.Size = new System.Drawing.Size(195, 119);
            this.bunifuTileButtonConnect.TabIndex = 4;
            this.bunifuTileButtonConnect.Click += new System.EventHandler(this.bunifuTileButton1_Click);
            // 
            // bunifuTileButtonHumedad
            // 
            this.bunifuTileButtonHumedad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(197)))), ((int)(((byte)(185)))));
            this.bunifuTileButtonHumedad.color = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(197)))), ((int)(((byte)(185)))));
            this.bunifuTileButtonHumedad.colorActive = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(242)))));
            this.bunifuTileButtonHumedad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bunifuTileButtonHumedad.Font = new System.Drawing.Font("Cascadia Code", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuTileButtonHumedad.ForeColor = System.Drawing.Color.Black;
            this.bunifuTileButtonHumedad.Image = ((System.Drawing.Image)(resources.GetObject("bunifuTileButtonHumedad.Image")));
            this.bunifuTileButtonHumedad.ImagePosition = 15;
            this.bunifuTileButtonHumedad.ImageZoom = 45;
            this.bunifuTileButtonHumedad.LabelPosition = 32;
            this.bunifuTileButtonHumedad.LabelText = "Humedad y Aire";
            this.bunifuTileButtonHumedad.Location = new System.Drawing.Point(17, 177);
            this.bunifuTileButtonHumedad.Margin = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.bunifuTileButtonHumedad.Name = "bunifuTileButtonHumedad";
            this.bunifuTileButtonHumedad.Size = new System.Drawing.Size(195, 148);
            this.bunifuTileButtonHumedad.TabIndex = 3;
            this.bunifuTileButtonHumedad.Click += new System.EventHandler(this.bunifuTileButtonHumedad_Click);
            // 
            // bunifuTileButtonTemp
            // 
            this.bunifuTileButtonTemp.AllowDrop = true;
            this.bunifuTileButtonTemp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(197)))), ((int)(((byte)(185)))));
            this.bunifuTileButtonTemp.color = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(197)))), ((int)(((byte)(185)))));
            this.bunifuTileButtonTemp.colorActive = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(242)))));
            this.bunifuTileButtonTemp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bunifuTileButtonTemp.Font = new System.Drawing.Font("Cascadia Code", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuTileButtonTemp.ForeColor = System.Drawing.Color.Black;
            this.bunifuTileButtonTemp.Image = ((System.Drawing.Image)(resources.GetObject("bunifuTileButtonTemp.Image")));
            this.bunifuTileButtonTemp.ImagePosition = 20;
            this.bunifuTileButtonTemp.ImageZoom = 35;
            this.bunifuTileButtonTemp.LabelPosition = 40;
            this.bunifuTileButtonTemp.LabelText = "Temperatura";
            this.bunifuTileButtonTemp.Location = new System.Drawing.Point(17, 16);
            this.bunifuTileButtonTemp.Margin = new System.Windows.Forms.Padding(9, 7, 9, 7);
            this.bunifuTileButtonTemp.Name = "bunifuTileButtonTemp";
            this.bunifuTileButtonTemp.Size = new System.Drawing.Size(195, 148);
            this.bunifuTileButtonTemp.TabIndex = 2;
            this.bunifuTileButtonTemp.Click += new System.EventHandler(this.bunifuTileButtonTemp_Click);
            // 
            // bunifuCardsFecha
            // 
            this.bunifuCardsFecha.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(93)))), ((int)(((byte)(86)))));
            this.bunifuCardsFecha.BorderRadius = 5;
            this.bunifuCardsFecha.BottomSahddow = true;
            this.bunifuCardsFecha.color = System.Drawing.Color.White;
            this.bunifuCardsFecha.Controls.Add(this.bunifuLabel1);
            this.bunifuCardsFecha.Controls.Add(this.bunifuLabelDia);
            this.bunifuCardsFecha.Controls.Add(this.bunifuLabelHora);
            this.bunifuCardsFecha.Controls.Add(this.bunifuLabelFecha);
            this.bunifuCardsFecha.LeftSahddow = false;
            this.bunifuCardsFecha.Location = new System.Drawing.Point(4, 782);
            this.bunifuCardsFecha.Margin = new System.Windows.Forms.Padding(4);
            this.bunifuCardsFecha.Name = "bunifuCardsFecha";
            this.bunifuCardsFecha.RightSahddow = true;
            this.bunifuCardsFecha.ShadowDepth = 20;
            this.bunifuCardsFecha.Size = new System.Drawing.Size(229, 239);
            this.bunifuCardsFecha.TabIndex = 1;
            // 
            // bunifuLabel1
            // 
            this.bunifuLabel1.AllowParentOverrides = false;
            this.bunifuLabel1.AutoEllipsis = false;
            this.bunifuLabel1.CursorType = null;
            this.bunifuLabel1.Font = new System.Drawing.Font("Cascadia Code", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuLabel1.ForeColor = System.Drawing.Color.White;
            this.bunifuLabel1.Location = new System.Drawing.Point(17, 28);
            this.bunifuLabel1.Margin = new System.Windows.Forms.Padding(4);
            this.bunifuLabel1.Name = "bunifuLabel1";
            this.bunifuLabel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.bunifuLabel1.Size = new System.Drawing.Size(176, 24);
            this.bunifuLabel1.TabIndex = 5;
            this.bunifuLabel1.Text = "LA PAZ - BOLIVIA";
            this.bunifuLabel1.TextAlignment = System.Drawing.ContentAlignment.TopLeft;
            this.bunifuLabel1.TextFormat = Bunifu.UI.WinForms.BunifuLabel.TextFormattingOptions.Default;
            this.bunifuLabel1.Click += new System.EventHandler(this.bunifuLabel1_Click);
            // 
            // bunifuLabelDia
            // 
            this.bunifuLabelDia.AllowParentOverrides = false;
            this.bunifuLabelDia.AutoEllipsis = false;
            this.bunifuLabelDia.CursorType = null;
            this.bunifuLabelDia.Font = new System.Drawing.Font("Cascadia Code", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuLabelDia.ForeColor = System.Drawing.Color.White;
            this.bunifuLabelDia.Location = new System.Drawing.Point(17, 69);
            this.bunifuLabelDia.Margin = new System.Windows.Forms.Padding(4);
            this.bunifuLabelDia.Name = "bunifuLabelDia";
            this.bunifuLabelDia.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.bunifuLabelDia.Size = new System.Drawing.Size(45, 34);
            this.bunifuLabelDia.TabIndex = 4;
            this.bunifuLabelDia.Text = "DIA";
            this.bunifuLabelDia.TextAlignment = System.Drawing.ContentAlignment.TopLeft;
            this.bunifuLabelDia.TextFormat = Bunifu.UI.WinForms.BunifuLabel.TextFormattingOptions.Default;
            // 
            // bunifuLabelHora
            // 
            this.bunifuLabelHora.AllowParentOverrides = false;
            this.bunifuLabelHora.AutoEllipsis = false;
            this.bunifuLabelHora.CursorType = null;
            this.bunifuLabelHora.Font = new System.Drawing.Font("Cascadia Code", 14F, System.Drawing.FontStyle.Bold);
            this.bunifuLabelHora.ForeColor = System.Drawing.Color.White;
            this.bunifuLabelHora.Location = new System.Drawing.Point(17, 175);
            this.bunifuLabelHora.Margin = new System.Windows.Forms.Padding(4);
            this.bunifuLabelHora.Name = "bunifuLabelHora";
            this.bunifuLabelHora.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.bunifuLabelHora.Size = new System.Drawing.Size(52, 30);
            this.bunifuLabelHora.TabIndex = 3;
            this.bunifuLabelHora.Text = "HORA";
            this.bunifuLabelHora.TextAlignment = System.Drawing.ContentAlignment.TopLeft;
            this.bunifuLabelHora.TextFormat = Bunifu.UI.WinForms.BunifuLabel.TextFormattingOptions.Default;
            // 
            // bunifuLabelFecha
            // 
            this.bunifuLabelFecha.AllowParentOverrides = false;
            this.bunifuLabelFecha.AutoEllipsis = false;
            this.bunifuLabelFecha.Cursor = System.Windows.Forms.Cursors.Default;
            this.bunifuLabelFecha.CursorType = System.Windows.Forms.Cursors.Default;
            this.bunifuLabelFecha.Font = new System.Drawing.Font("Cascadia Code", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuLabelFecha.ForeColor = System.Drawing.Color.White;
            this.bunifuLabelFecha.Location = new System.Drawing.Point(17, 122);
            this.bunifuLabelFecha.Margin = new System.Windows.Forms.Padding(4);
            this.bunifuLabelFecha.Name = "bunifuLabelFecha";
            this.bunifuLabelFecha.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.bunifuLabelFecha.Size = new System.Drawing.Size(70, 32);
            this.bunifuLabelFecha.TabIndex = 2;
            this.bunifuLabelFecha.Text = "FECHA";
            this.bunifuLabelFecha.TextAlignment = System.Drawing.ContentAlignment.TopLeft;
            this.bunifuLabelFecha.TextFormat = Bunifu.UI.WinForms.BunifuLabel.TextFormattingOptions.Default;
            // 
            // bunifuPanel1
            // 
            this.bunifuPanel1.BackgroundColor = System.Drawing.Color.Transparent;
            this.bunifuPanel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuPanel1.BackgroundImage")));
            this.bunifuPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bunifuPanel1.BorderColor = System.Drawing.Color.Transparent;
            this.bunifuPanel1.BorderRadius = 3;
            this.bunifuPanel1.BorderThickness = 1;
            this.bunifuPanel1.Location = new System.Drawing.Point(241, 2);
            this.bunifuPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.bunifuPanel1.Name = "bunifuPanel1";
            this.bunifuPanel1.ShowBorders = true;
            this.bunifuPanel1.Size = new System.Drawing.Size(1860, 1019);
            this.bunifuPanel1.TabIndex = 2;
            this.bunifuPanel1.Click += new System.EventHandler(this.bunifuPanel1_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(36)))), ((int)(((byte)(34)))));
            this.ClientSize = new System.Drawing.Size(1924, 1023);
            this.Controls.Add(this.bunifuPanel1);
            this.Controls.Add(this.bunifuCardsFecha);
            this.Controls.Add(this.bunifuCardsBoton);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Main_Load);
            this.bunifuCardsBoton.ResumeLayout(false);
            this.bunifuCardsFecha.ResumeLayout(false);
            this.bunifuCardsFecha.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Bunifu.Framework.UI.BunifuCards bunifuCardsBoton;
        private Bunifu.Framework.UI.BunifuCards bunifuCardsFecha;
        private Bunifu.Framework.UI.BunifuTileButton bunifuTileButtonTemp;
        private Bunifu.Framework.UI.BunifuTileButton bunifuTileButtonHumedad;
        private Bunifu.UI.WinForms.BunifuLabel bunifuLabelFecha;
        private System.Windows.Forms.Timer timer1;
        private Bunifu.UI.WinForms.BunifuLabel bunifuLabelHora;
        private Bunifu.UI.WinForms.BunifuLabel bunifuLabelDia;
        private Bunifu.UI.WinForms.BunifuLabel bunifuLabel1;
        private Bunifu.UI.WinForms.BunifuPanel bunifuPanel1;
        private Bunifu.Framework.UI.BunifuTileButton bunifuTileButtonLuminosidad;
        private Bunifu.Framework.UI.BunifuTileButton bunifuTileButtonConnect;
        private Bunifu.Framework.UI.BunifuTileButton bunifuTileButton1;
    }
}


