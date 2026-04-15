namespace Conversor_Archivos_Audio
{
    partial class PanelConversor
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PanelConversor));
            label1 = new Label();
            cbx_formato = new ComboBox();
            cbx_calidad = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            cbx_bitrate = new ComboBox();
            label4 = new Label();
            groupBox1 = new GroupBox();
            label7 = new Label();
            label6 = new Label();
            comboBox1 = new ComboBox();
            cbx_presets = new ComboBox();
            btn_definepath = new Button();
            txt_filepath = new TextBox();
            groupBox2 = new GroupBox();
            chk_limitador = new CheckBox();
            toolTip1 = new ToolTip(components);
            btn_limpiar = new Button();
            btn_MusicBrainz = new Button();
            btn_ITunes = new Button();
            progressBar1 = new ProgressBar();
            lbl_percentage = new Label();
            label5 = new Label();
            button1 = new Button();
            listView1 = new ListView();
            btn_cancelar = new Button();
            btn_buscar = new Button();
            pbx_coverart = new PictureBox();
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            menu_abrir = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripMenuItem3 = new ToolStripMenuItem();
            groupBox3 = new GroupBox();
            pictureBox1 = new PictureBox();
            txt_BusquedaCover = new TextBox();
            btn_CoverArtArchive = new Button();
            ayudaToolStripMenuItem = new ToolStripMenuItem();
            acercaDeToolStripMenuItem = new ToolStripMenuItem();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbx_coverart).BeginInit();
            menuStrip1.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AllowDrop = true;
            label1.Location = new Point(15, 22);
            label1.Name = "label1";
            label1.Size = new Size(244, 21);
            label1.TabIndex = 1;
            label1.Text = "Buscar archivos o arrastre y suelte el archivo";
            // 
            // cbx_formato
            // 
            cbx_formato.FormattingEnabled = true;
            cbx_formato.Location = new Point(77, 25);
            cbx_formato.Name = "cbx_formato";
            cbx_formato.Size = new Size(204, 23);
            cbx_formato.TabIndex = 0;
            // 
            // cbx_calidad
            // 
            cbx_calidad.FormattingEnabled = true;
            cbx_calidad.Location = new Point(77, 54);
            cbx_calidad.Name = "cbx_calidad";
            cbx_calidad.Size = new Size(204, 23);
            cbx_calidad.TabIndex = 1;
            cbx_calidad.SelectedIndexChanged += cbx_calidad_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AllowDrop = true;
            label2.Location = new Point(12, 26);
            label2.Name = "label2";
            label2.Size = new Size(59, 21);
            label2.TabIndex = 4;
            label2.Text = "Formato";
            // 
            // label3
            // 
            label3.AllowDrop = true;
            label3.Location = new Point(12, 57);
            label3.Name = "label3";
            label3.Size = new Size(59, 21);
            label3.TabIndex = 5;
            label3.Text = "Calidad";
            // 
            // cbx_bitrate
            // 
            cbx_bitrate.FormattingEnabled = true;
            cbx_bitrate.Location = new Point(77, 83);
            cbx_bitrate.Name = "cbx_bitrate";
            cbx_bitrate.Size = new Size(204, 23);
            cbx_bitrate.TabIndex = 2;
            // 
            // label4
            // 
            label4.AllowDrop = true;
            label4.Location = new Point(12, 86);
            label4.Name = "label4";
            label4.Size = new Size(59, 21);
            label4.TabIndex = 7;
            label4.Text = "BitRate";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(cbx_presets);
            groupBox1.Location = new Point(464, 338);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(300, 127);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Presets para conversión rápida";
            toolTip1.SetToolTip(groupBox1, "Selecciona una opción para que el programa seleccione automáticamente configuraciones pre-establecidas");
            // 
            // label7
            // 
            label7.Location = new Point(23, 64);
            label7.Name = "label7";
            label7.Size = new Size(90, 18);
            label7.TabIndex = 14;
            label7.Text = "Escoge Preset";
            label7.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            label6.Location = new Point(23, 21);
            label6.Name = "label6";
            label6.Size = new Size(90, 18);
            label6.TabIndex = 13;
            label6.Text = "Escoge formato";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(23, 40);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(258, 23);
            comboBox1.TabIndex = 0;
            // 
            // cbx_presets
            // 
            cbx_presets.FormattingEnabled = true;
            cbx_presets.Location = new Point(23, 82);
            cbx_presets.Name = "cbx_presets";
            cbx_presets.Size = new Size(258, 23);
            cbx_presets.TabIndex = 1;
            cbx_presets.SelectedIndexChanged += cbx_presets_SelectedIndexChanged;
            // 
            // btn_definepath
            // 
            btn_definepath.Location = new Point(703, 480);
            btn_definepath.Name = "btn_definepath";
            btn_definepath.Size = new Size(27, 27);
            btn_definepath.TabIndex = 4;
            btn_definepath.Text = "...";
            btn_definepath.UseVisualStyleBackColor = true;
            btn_definepath.Click += btn_definepath_Click;
            // 
            // txt_filepath
            // 
            txt_filepath.BorderStyle = BorderStyle.FixedSingle;
            txt_filepath.Font = new Font("Roboto Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_filepath.ForeColor = Color.Gray;
            txt_filepath.Location = new Point(497, 483);
            txt_filepath.Name = "txt_filepath";
            txt_filepath.Size = new Size(200, 23);
            txt_filepath.TabIndex = 3;
            txt_filepath.Text = "Escoja una ruta de destino";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(chk_limitador);
            groupBox2.Controls.Add(cbx_calidad);
            groupBox2.Controls.Add(cbx_formato);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(cbx_bitrate);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(146, 338);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(300, 155);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Seleccione la calidad del archivo a convertir";
            // 
            // chk_limitador
            // 
            chk_limitador.AutoSize = true;
            chk_limitador.Location = new Point(77, 121);
            chk_limitador.Name = "chk_limitador";
            chk_limitador.Size = new Size(155, 19);
            chk_limitador.TabIndex = 8;
            chk_limitador.Text = "Añadir True Peak Limiter";
            chk_limitador.UseVisualStyleBackColor = true;
            // 
            // btn_limpiar
            // 
            btn_limpiar.Image = (Image)resources.GetObject("btn_limpiar.Image");
            btn_limpiar.Location = new Point(15, 457);
            btn_limpiar.Name = "btn_limpiar";
            btn_limpiar.Size = new Size(33, 33);
            btn_limpiar.TabIndex = 6;
            btn_limpiar.TextImageRelation = TextImageRelation.TextAboveImage;
            toolTip1.SetToolTip(btn_limpiar, "Limpiar");
            btn_limpiar.UseVisualStyleBackColor = true;
            btn_limpiar.Click += btn_limpiar_Click;
            // 
            // btn_MusicBrainz
            // 
            btn_MusicBrainz.Location = new Point(291, 16);
            btn_MusicBrainz.Name = "btn_MusicBrainz";
            btn_MusicBrainz.Size = new Size(108, 27);
            btn_MusicBrainz.TabIndex = 18;
            btn_MusicBrainz.Text = "MusicBrainz";
            toolTip1.SetToolTip(btn_MusicBrainz, "Consultar Metadatos en MusicBrainz");
            btn_MusicBrainz.UseVisualStyleBackColor = true;
            btn_MusicBrainz.Click += btn_MusicBrainz_Click;
            // 
            // btn_ITunes
            // 
            btn_ITunes.Location = new Point(519, 16);
            btn_ITunes.Name = "btn_ITunes";
            btn_ITunes.Size = new Size(108, 27);
            btn_ITunes.TabIndex = 20;
            btn_ITunes.Text = "ITunes";
            toolTip1.SetToolTip(btn_ITunes, "Consultar Cover Art en ITunes");
            btn_ITunes.UseVisualStyleBackColor = true;
            btn_ITunes.Click += btn_ITunes_Click;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(15, 539);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(286, 23);
            progressBar1.TabIndex = 10;
            // 
            // lbl_percentage
            // 
            lbl_percentage.Location = new Point(211, 513);
            lbl_percentage.Name = "lbl_percentage";
            lbl_percentage.Size = new Size(90, 23);
            lbl_percentage.TabIndex = 11;
            lbl_percentage.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            label5.Location = new Point(15, 513);
            label5.Name = "label5";
            label5.Size = new Size(90, 23);
            label5.TabIndex = 12;
            label5.Text = "Progreso";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // button1
            // 
            button1.Location = new Point(455, 521);
            button1.Name = "button1";
            button1.Size = new Size(242, 41);
            button1.TabIndex = 5;
            button1.Text = "Comenzar conversión";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // listView1
            // 
            listView1.BackColor = SystemColors.ScrollBar;
            listView1.LabelEdit = true;
            listView1.Location = new Point(15, 48);
            listView1.Name = "listView1";
            listView1.Size = new Size(946, 274);
            listView1.TabIndex = 14;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.DragDrop += ListView_DragDrop;
            listView1.DragEnter += ListView_DragEnter;
            listView1.KeyDown += listView1_KeyDown;
            listView1.MouseDoubleClick += listView1_MouseDoubleClick;
            // 
            // btn_cancelar
            // 
            btn_cancelar.Location = new Point(703, 521);
            btn_cancelar.Name = "btn_cancelar";
            btn_cancelar.Size = new Size(242, 41);
            btn_cancelar.TabIndex = 15;
            btn_cancelar.Text = "Cancelar conversión";
            btn_cancelar.UseVisualStyleBackColor = true;
            btn_cancelar.Click += btn_cancelar_Click;
            // 
            // btn_buscar
            // 
            btn_buscar.Location = new Point(258, 15);
            btn_buscar.Name = "btn_buscar";
            btn_buscar.Size = new Size(27, 27);
            btn_buscar.TabIndex = 0;
            btn_buscar.Text = "...";
            btn_buscar.UseVisualStyleBackColor = true;
            btn_buscar.Click += btn_buscar_Click_1;
            // 
            // pbx_coverart
            // 
            pbx_coverart.Location = new Point(15, 338);
            pbx_coverart.Name = "pbx_coverart";
            pbx_coverart.Size = new Size(113, 113);
            pbx_coverart.TabIndex = 17;
            pbx_coverart.TabStop = false;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, ayudaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1003, 24);
            menuStrip1.TabIndex = 18;
            menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { menu_abrir, toolStripSeparator1, toolStripMenuItem3 });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(60, 20);
            toolStripMenuItem1.Text = "Archivo";
            // 
            // menu_abrir
            // 
            menu_abrir.Name = "menu_abrir";
            menu_abrir.Size = new Size(180, 22);
            menu_abrir.Text = "Abrir...";
            menu_abrir.Click += menu_abrir_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(177, 6);
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(180, 22);
            toolStripMenuItem3.Text = "Cerrar";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(pictureBox1);
            groupBox3.Controls.Add(txt_BusquedaCover);
            groupBox3.Controls.Add(btn_ITunes);
            groupBox3.Controls.Add(btn_CoverArtArchive);
            groupBox3.Controls.Add(btn_MusicBrainz);
            groupBox3.Controls.Add(label1);
            groupBox3.Controls.Add(lbl_percentage);
            groupBox3.Controls.Add(btn_cancelar);
            groupBox3.Controls.Add(pbx_coverart);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(button1);
            groupBox3.Controls.Add(btn_buscar);
            groupBox3.Controls.Add(progressBar1);
            groupBox3.Controls.Add(btn_limpiar);
            groupBox3.Controls.Add(groupBox2);
            groupBox3.Controls.Add(btn_definepath);
            groupBox3.Controls.Add(groupBox1);
            groupBox3.Controls.Add(listView1);
            groupBox3.Controls.Add(txt_filepath);
            groupBox3.Location = new Point(12, 27);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(979, 583);
            groupBox3.TabIndex = 19;
            groupBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(870, 20);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(22, 22);
            pictureBox1.TabIndex = 22;
            pictureBox1.TabStop = false;
            // 
            // txt_BusquedaCover
            // 
            txt_BusquedaCover.Location = new Point(669, 19);
            txt_BusquedaCover.Name = "txt_BusquedaCover";
            txt_BusquedaCover.Size = new Size(223, 23);
            txt_BusquedaCover.TabIndex = 21;
            // 
            // btn_CoverArtArchive
            // 
            btn_CoverArtArchive.Location = new Point(405, 16);
            btn_CoverArtArchive.Name = "btn_CoverArtArchive";
            btn_CoverArtArchive.Size = new Size(108, 27);
            btn_CoverArtArchive.TabIndex = 19;
            btn_CoverArtArchive.Text = "Cover Art Archive";
            btn_CoverArtArchive.UseVisualStyleBackColor = true;
            btn_CoverArtArchive.Click += btn_CoverArtArchive_Click;
            // 
            // ayudaToolStripMenuItem
            // 
            ayudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { acercaDeToolStripMenuItem });
            ayudaToolStripMenuItem.Name = "ayudaToolStripMenuItem";
            ayudaToolStripMenuItem.Size = new Size(53, 20);
            ayudaToolStripMenuItem.Text = "Ayuda";
            // 
            // acercaDeToolStripMenuItem
            // 
            acercaDeToolStripMenuItem.Name = "acercaDeToolStripMenuItem";
            acercaDeToolStripMenuItem.Size = new Size(180, 22);
            acercaDeToolStripMenuItem.Text = "Acerca de...";
            // 
            // PanelConversor
            // 
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(1003, 640);
            Controls.Add(groupBox3);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "PanelConversor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Simple Audio Converter v1.8";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbx_coverart).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private Label label1;
        private ComboBox cbx_formato;
        private ComboBox cbx_calidad;
        private Label label2;
        private Label label3;
        private ComboBox cbx_bitrate;
        private Label label4;
        private GroupBox groupBox1;
        private ComboBox cbx_presets;
        private Button btn_definepath;
        private TextBox txt_filepath;
        private GroupBox groupBox2;
        private ToolTip toolTip1;
        private ProgressBar progressBar1;
        private Label lbl_percentage;
        private Label label5;
        private Button button1;
        private ListView listView1;
        private Button btn_cancelar;
        private Button btn_buscar;
        private Button btn_limpiar;
        private PictureBox pbx_coverart;
        private ComboBox comboBox1;
        private CheckBox chk_limitador;
        private Label label7;
        private Label label6;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem menu_abrir;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem toolStripMenuItem3;
        private GroupBox groupBox3;
        private Button btn_MusicBrainz;
        private Button btn_CoverArtArchive;
        private Button btn_ITunes;
        private TextBox txt_BusquedaCover;
        private PictureBox pictureBox1;
        private ToolStripMenuItem ayudaToolStripMenuItem;
        private ToolStripMenuItem acercaDeToolStripMenuItem;
    }
}
