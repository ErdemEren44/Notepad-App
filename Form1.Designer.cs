namespace NotDefteri;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;
    private MenuStrip menuStrip1;
    private ToolStripMenuItem fileMenu;
    private ToolStripMenuItem newMenuItem;
    private ToolStripMenuItem openMenuItem;
    private ToolStripMenuItem saveMenuItem;
    private ToolStripMenuItem saveAsMenuItem;
    private ToolStripMenuItem exitMenuItem;
    private ToolStripMenuItem editMenu;
    private ToolStripMenuItem cutMenuItem;
    private ToolStripMenuItem copyMenuItem;
    private ToolStripMenuItem pasteMenuItem;
    private ToolStripMenuItem selectAllMenuItem;
    private ToolStripMenuItem formatMenu;
    private ToolStripMenuItem wordWrapMenuItem;
    private ToolStripMenuItem fontMenuItem;
    private RichTextBox editor;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;
    private OpenFileDialog openFileDialog1;
    private SaveFileDialog saveFileDialog1;
    private FontDialog fontDialog1;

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
        this.components = new System.ComponentModel.Container();
        this.menuStrip1 = new MenuStrip();
        this.fileMenu = new ToolStripMenuItem();
        this.newMenuItem = new ToolStripMenuItem();
        this.openMenuItem = new ToolStripMenuItem();
        this.saveMenuItem = new ToolStripMenuItem();
        this.saveAsMenuItem = new ToolStripMenuItem();
        this.exitMenuItem = new ToolStripMenuItem();
        this.editMenu = new ToolStripMenuItem();
        this.cutMenuItem = new ToolStripMenuItem();
        this.copyMenuItem = new ToolStripMenuItem();
        this.pasteMenuItem = new ToolStripMenuItem();
        this.selectAllMenuItem = new ToolStripMenuItem();
        this.formatMenu = new ToolStripMenuItem();
        this.wordWrapMenuItem = new ToolStripMenuItem();
        this.fontMenuItem = new ToolStripMenuItem();
        this.editor = new RichTextBox();
        this.statusStrip = new StatusStrip();
        this.statusLabel = new ToolStripStatusLabel();
        this.openFileDialog1 = new OpenFileDialog();
        this.saveFileDialog1 = new SaveFileDialog();
        this.fontDialog1 = new FontDialog();

        // MenuStrip
        this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
        this.menuStrip1.Location = new System.Drawing.Point(0, 0);
        this.menuStrip1.Name = "menuStrip1";
        this.menuStrip1.Size = new System.Drawing.Size(800, 33);
        this.menuStrip1.TabIndex = 0;
        this.menuStrip1.Text = "menuStrip1";

        // File Menu
        this.fileMenu.Name = "fileMenu";
        this.fileMenu.Text = "Dosya";
        this.newMenuItem.Name = "newMenuItem";
        this.newMenuItem.Text = "Yeni";
        this.newMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N;
        this.openMenuItem.Name = "openMenuItem";
        this.openMenuItem.Text = "Aç...";
        this.openMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O;
        this.saveMenuItem.Name = "saveMenuItem";
        this.saveMenuItem.Text = "Kaydet";
        this.saveMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S;
        this.saveAsMenuItem.Name = "saveAsMenuItem";
        this.saveAsMenuItem.Text = "Farklı Kaydet...";
        this.saveAsMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.S;
        this.exitMenuItem.Name = "exitMenuItem";
        this.exitMenuItem.Text = "Çıkış";
        this.exitMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.W;
        this.fileMenu.DropDownItems.AddRange(new ToolStripItem[] { this.newMenuItem, this.openMenuItem, this.saveMenuItem, this.saveAsMenuItem, new ToolStripSeparator(), this.exitMenuItem });

        // Edit Menu
        this.editMenu.Name = "editMenu";
        this.editMenu.Text = "Düzen";
        this.cutMenuItem.Name = "cutMenuItem";
        this.cutMenuItem.Text = "Kes";
        this.cutMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X;
        this.copyMenuItem.Name = "copyMenuItem";
        this.copyMenuItem.Text = "Kopyala";
        this.copyMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C;
        this.pasteMenuItem.Name = "pasteMenuItem";
        this.pasteMenuItem.Text = "Yapıştır";
        this.pasteMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V;
        this.selectAllMenuItem.Name = "selectAllMenuItem";
        this.selectAllMenuItem.Text = "Tümünü Seç";
        this.selectAllMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.A;
        this.editMenu.DropDownItems.AddRange(new ToolStripItem[] { this.cutMenuItem, this.copyMenuItem, this.pasteMenuItem, new ToolStripSeparator(), this.selectAllMenuItem });

        // Format Menu
        this.formatMenu.Name = "formatMenu";
        this.formatMenu.Text = "Biçim";
        this.wordWrapMenuItem.Name = "wordWrapMenuItem";
        this.wordWrapMenuItem.Text = "Sözcük Kaydırma";
        this.wordWrapMenuItem.Checked = true;
        this.wordWrapMenuItem.CheckOnClick = true;
        this.fontMenuItem.Name = "fontMenuItem";
        this.fontMenuItem.Text = "Yazı Tipi...";
        this.formatMenu.DropDownItems.AddRange(new ToolStripItem[] { this.wordWrapMenuItem, this.fontMenuItem });

        this.menuStrip1.Items.AddRange(new ToolStripItem[] { this.fileMenu, this.editMenu, this.formatMenu });

        // RichTextBox Editor
        this.editor.Dock = DockStyle.Fill;
        this.editor.BorderStyle = BorderStyle.None;
        this.editor.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.editor.WordWrap = true;
        this.editor.HideSelection = false;

        // StatusStrip
        this.statusStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
        this.statusStrip.Items.AddRange(new ToolStripItem[] { this.statusLabel });
        this.statusLabel.Text = "Hazır";

        // Open/Save dialogs
        this.openFileDialog1.Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
        this.saveFileDialog1.Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";

        // Form
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 450);
        this.Controls.Add(this.editor);
        this.Controls.Add(this.statusStrip);
        this.Controls.Add(this.menuStrip1);
        this.MainMenuStrip = this.menuStrip1;
        this.Name = "Form1";
        this.Text = "Not Defteri";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.WindowState = FormWindowState.Maximized;

        // Event bindings
        this.newMenuItem.Click += new System.EventHandler(this.NewFile);
        this.openMenuItem.Click += new System.EventHandler(this.OpenFile);
        this.saveMenuItem.Click += new System.EventHandler(this.SaveFile);
        this.saveAsMenuItem.Click += new System.EventHandler(this.SaveFileAs);
        this.exitMenuItem.Click += new System.EventHandler(this.ExitApp);
        this.cutMenuItem.Click += new System.EventHandler(this.CutText);
        this.copyMenuItem.Click += new System.EventHandler(this.CopyText);
        this.pasteMenuItem.Click += new System.EventHandler(this.PasteText);
        this.selectAllMenuItem.Click += new System.EventHandler(this.SelectAllText);
        this.wordWrapMenuItem.CheckedChanged += new System.EventHandler(this.ToggleWordWrap);
        this.fontMenuItem.Click += new System.EventHandler(this.ChangeFont);
        this.editor.TextChanged += new System.EventHandler(this.EditorTextChanged);
    }

    #endregion
}
