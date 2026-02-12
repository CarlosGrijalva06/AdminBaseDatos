namespace MongoDB
{
    partial class Form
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
            slt_Referencia = new MaterialSkin.Controls.MaterialSingleLineTextField();
            materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            materialLabel2 = new MaterialSkin.Controls.MaterialLabel();
            slt_Cliente = new MaterialSkin.Controls.MaterialSingleLineTextField();
            materialLabel3 = new MaterialSkin.Controls.MaterialLabel();
            slt_Pedimento = new MaterialSkin.Controls.MaterialSingleLineTextField();
            cbx_Status = new ComboBox();
            materialLabel4 = new MaterialSkin.Controls.MaterialLabel();
            Btn_Guardar = new MaterialSkin.Controls.MaterialFlatButton();
            materialFlatButton1 = new MaterialSkin.Controls.MaterialFlatButton();
            dtg_Busqueda = new DataGridView();
            slt_Buscar = new MaterialSkin.Controls.MaterialSingleLineTextField();
            cbx_CampoBuscar = new ComboBox();
            btn_Buscar = new MaterialSkin.Controls.MaterialFlatButton();
            Btn_Eliminar = new MaterialSkin.Controls.MaterialFlatButton();
            ((System.ComponentModel.ISupportInitialize)dtg_Busqueda).BeginInit();
            SuspendLayout();
            // 
            // slt_Referencia
            // 
            slt_Referencia.Depth = 0;
            slt_Referencia.Hint = "";
            slt_Referencia.Location = new Point(155, 170);
            slt_Referencia.MaxLength = 32767;
            slt_Referencia.MouseState = MaterialSkin.MouseState.HOVER;
            slt_Referencia.Name = "slt_Referencia";
            slt_Referencia.PasswordChar = '\0';
            slt_Referencia.SelectedText = "";
            slt_Referencia.SelectionLength = 0;
            slt_Referencia.SelectionStart = 0;
            slt_Referencia.Size = new Size(262, 23);
            slt_Referencia.TabIndex = 0;
            slt_Referencia.TabStop = false;
            slt_Referencia.UseSystemPasswordChar = false;
            // 
            // materialLabel1
            // 
            materialLabel1.AutoSize = true;
            materialLabel1.Depth = 0;
            materialLabel1.Font = new Font("Roboto", 11F);
            materialLabel1.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialLabel1.Location = new Point(46, 170);
            materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel1.Name = "materialLabel1";
            materialLabel1.Size = new Size(80, 19);
            materialLabel1.TabIndex = 1;
            materialLabel1.Text = "Referencia";
            // 
            // materialLabel2
            // 
            materialLabel2.AutoSize = true;
            materialLabel2.Depth = 0;
            materialLabel2.Font = new Font("Roboto", 11F);
            materialLabel2.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialLabel2.Location = new Point(46, 229);
            materialLabel2.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel2.Name = "materialLabel2";
            materialLabel2.Size = new Size(56, 19);
            materialLabel2.TabIndex = 3;
            materialLabel2.Text = "Cliente";
            // 
            // slt_Cliente
            // 
            slt_Cliente.Depth = 0;
            slt_Cliente.Hint = "";
            slt_Cliente.Location = new Point(155, 229);
            slt_Cliente.MaxLength = 32767;
            slt_Cliente.MouseState = MaterialSkin.MouseState.HOVER;
            slt_Cliente.Name = "slt_Cliente";
            slt_Cliente.PasswordChar = '\0';
            slt_Cliente.SelectedText = "";
            slt_Cliente.SelectionLength = 0;
            slt_Cliente.SelectionStart = 0;
            slt_Cliente.Size = new Size(262, 23);
            slt_Cliente.TabIndex = 2;
            slt_Cliente.TabStop = false;
            slt_Cliente.UseSystemPasswordChar = false;
            // 
            // materialLabel3
            // 
            materialLabel3.AutoSize = true;
            materialLabel3.Depth = 0;
            materialLabel3.Font = new Font("Roboto", 11F);
            materialLabel3.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialLabel3.Location = new Point(46, 296);
            materialLabel3.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel3.Name = "materialLabel3";
            materialLabel3.Size = new Size(81, 19);
            materialLabel3.TabIndex = 5;
            materialLabel3.Text = "Pedimento";
            // 
            // slt_Pedimento
            // 
            slt_Pedimento.Depth = 0;
            slt_Pedimento.Hint = "";
            slt_Pedimento.Location = new Point(155, 296);
            slt_Pedimento.MaxLength = 32767;
            slt_Pedimento.MouseState = MaterialSkin.MouseState.HOVER;
            slt_Pedimento.Name = "slt_Pedimento";
            slt_Pedimento.PasswordChar = '\0';
            slt_Pedimento.SelectedText = "";
            slt_Pedimento.SelectionLength = 0;
            slt_Pedimento.SelectionStart = 0;
            slt_Pedimento.Size = new Size(262, 23);
            slt_Pedimento.TabIndex = 4;
            slt_Pedimento.TabStop = false;
            slt_Pedimento.UseSystemPasswordChar = false;
            slt_Pedimento.KeyPress += slt_Pedimento_KeyPress;
            // 
            // cbx_Status
            // 
            cbx_Status.DropDownStyle = ComboBoxStyle.DropDownList;
            cbx_Status.FormattingEnabled = true;
            cbx_Status.Items.AddRange(new object[] { "Captura", "Validado", "Pagado", "Despachado" });
            cbx_Status.Location = new Point(217, 348);
            cbx_Status.Name = "cbx_Status";
            cbx_Status.Size = new Size(200, 33);
            cbx_Status.TabIndex = 6;
            // 
            // materialLabel4
            // 
            materialLabel4.AutoSize = true;
            materialLabel4.Depth = 0;
            materialLabel4.Font = new Font("Roboto", 11F);
            materialLabel4.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialLabel4.Location = new Point(46, 356);
            materialLabel4.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel4.Name = "materialLabel4";
            materialLabel4.Size = new Size(134, 19);
            materialLabel4.TabIndex = 7;
            materialLabel4.Text = "Status Documento";
            // 
            // Btn_Guardar
            // 
            Btn_Guardar.AutoSize = true;
            Btn_Guardar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Btn_Guardar.Depth = 0;
            Btn_Guardar.Icon = null;
            Btn_Guardar.Location = new Point(333, 427);
            Btn_Guardar.Margin = new Padding(4, 6, 4, 6);
            Btn_Guardar.MouseState = MaterialSkin.MouseState.HOVER;
            Btn_Guardar.Name = "Btn_Guardar";
            Btn_Guardar.Primary = false;
            Btn_Guardar.Size = new Size(84, 36);
            Btn_Guardar.TabIndex = 8;
            Btn_Guardar.Text = "Guardar";
            Btn_Guardar.UseVisualStyleBackColor = true;
            Btn_Guardar.Click += Btn_Guardar_Click;
            // 
            // materialFlatButton1
            // 
            materialFlatButton1.AutoSize = true;
            materialFlatButton1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialFlatButton1.Depth = 0;
            materialFlatButton1.Icon = null;
            materialFlatButton1.Location = new Point(13, 77);
            materialFlatButton1.Margin = new Padding(4, 6, 4, 6);
            materialFlatButton1.MouseState = MaterialSkin.MouseState.HOVER;
            materialFlatButton1.Name = "materialFlatButton1";
            materialFlatButton1.Primary = false;
            materialFlatButton1.Size = new Size(66, 36);
            materialFlatButton1.TabIndex = 9;
            materialFlatButton1.Text = "Nuevo";
            materialFlatButton1.UseVisualStyleBackColor = true;
            // 
            // dtg_Busqueda
            // 
            dtg_Busqueda.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtg_Busqueda.Location = new Point(449, 162);
            dtg_Busqueda.Name = "dtg_Busqueda";
            dtg_Busqueda.RowHeadersWidth = 40;
            dtg_Busqueda.Size = new Size(640, 301);
            dtg_Busqueda.TabIndex = 11;
            dtg_Busqueda.CellClick += dtg_Busqueda_CellClick;
            // 
            // slt_Buscar
            // 
            slt_Buscar.Depth = 0;
            slt_Buscar.Hint = "";
            slt_Buscar.Location = new Point(461, 122);
            slt_Buscar.MaxLength = 32767;
            slt_Buscar.MouseState = MaterialSkin.MouseState.HOVER;
            slt_Buscar.Name = "slt_Buscar";
            slt_Buscar.PasswordChar = '\0';
            slt_Buscar.SelectedText = "";
            slt_Buscar.SelectionLength = 0;
            slt_Buscar.SelectionStart = 0;
            slt_Buscar.Size = new Size(262, 23);
            slt_Buscar.TabIndex = 12;
            slt_Buscar.TabStop = false;
            slt_Buscar.UseSystemPasswordChar = false;
            slt_Buscar.TextChanged += slt_Buscar_TextChanged;
            // 
            // cbx_CampoBuscar
            // 
            cbx_CampoBuscar.DropDownStyle = ComboBoxStyle.DropDownList;
            cbx_CampoBuscar.FormattingEnabled = true;
            cbx_CampoBuscar.Items.AddRange(new object[] { "Referencia", "Cliente", "Pedimento", "Status" });
            cbx_CampoBuscar.Location = new Point(729, 112);
            cbx_CampoBuscar.Name = "cbx_CampoBuscar";
            cbx_CampoBuscar.Size = new Size(200, 33);
            cbx_CampoBuscar.TabIndex = 13;
            // 
            // btn_Buscar
            // 
            btn_Buscar.AutoSize = true;
            btn_Buscar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btn_Buscar.Depth = 0;
            btn_Buscar.Icon = null;
            btn_Buscar.Location = new Point(936, 112);
            btn_Buscar.Margin = new Padding(4, 6, 4, 6);
            btn_Buscar.MouseState = MaterialSkin.MouseState.HOVER;
            btn_Buscar.Name = "btn_Buscar";
            btn_Buscar.Primary = false;
            btn_Buscar.Size = new Size(74, 36);
            btn_Buscar.TabIndex = 14;
            btn_Buscar.Text = "Buscar";
            btn_Buscar.UseVisualStyleBackColor = true;
            // 
            // Btn_Eliminar
            // 
            Btn_Eliminar.AutoSize = true;
            Btn_Eliminar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Btn_Eliminar.Depth = 0;
            Btn_Eliminar.Icon = null;
            Btn_Eliminar.Location = new Point(55, 427);
            Btn_Eliminar.Margin = new Padding(4, 6, 4, 6);
            Btn_Eliminar.MouseState = MaterialSkin.MouseState.HOVER;
            Btn_Eliminar.Name = "Btn_Eliminar";
            Btn_Eliminar.Primary = false;
            Btn_Eliminar.Size = new Size(83, 36);
            Btn_Eliminar.TabIndex = 15;
            Btn_Eliminar.Text = "Eliminar";
            Btn_Eliminar.UseVisualStyleBackColor = true;
            Btn_Eliminar.Click += Btn_Eliminar_Click;
            // 
            // Form
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1129, 550);
            Controls.Add(Btn_Eliminar);
            Controls.Add(btn_Buscar);
            Controls.Add(cbx_CampoBuscar);
            Controls.Add(slt_Buscar);
            Controls.Add(dtg_Busqueda);
            Controls.Add(materialFlatButton1);
            Controls.Add(Btn_Guardar);
            Controls.Add(materialLabel4);
            Controls.Add(cbx_Status);
            Controls.Add(materialLabel3);
            Controls.Add(slt_Pedimento);
            Controls.Add(materialLabel2);
            Controls.Add(slt_Cliente);
            Controls.Add(materialLabel1);
            Controls.Add(slt_Referencia);
            Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(6, 8, 6, 8);
            MaximizeBox = false;
            Name = "Form";
            Text = "ADUANA";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dtg_Busqueda).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MaterialSkin.Controls.MaterialSingleLineTextField slt_Referencia;
        private MaterialSkin.Controls.MaterialLabel materialLabel1;
        private MaterialSkin.Controls.MaterialLabel materialLabel2;
        private MaterialSkin.Controls.MaterialSingleLineTextField slt_Cliente;
        private MaterialSkin.Controls.MaterialLabel materialLabel3;
        private MaterialSkin.Controls.MaterialSingleLineTextField slt_Pedimento;
        private ComboBox cbx_Status;
        private MaterialSkin.Controls.MaterialLabel materialLabel4;
        private MaterialSkin.Controls.MaterialFlatButton Btn_Guardar;
        private MaterialSkin.Controls.MaterialFlatButton materialFlatButton1;
        private DataGridView dtg_Busqueda;
        private MaterialSkin.Controls.MaterialSingleLineTextField slt_Buscar;
        private ComboBox cbx_CampoBuscar;
        private MaterialSkin.Controls.MaterialFlatButton btn_Buscar;
        private MaterialSkin.Controls.MaterialFlatButton Btn_Eliminar;
    }
}
