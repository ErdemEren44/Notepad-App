namespace NotDefteri;

public partial class Form1 : Form
{
    private string? currentFilePath;
    private bool isDirty = false;

    public Form1()
    {
        InitializeComponent();
        UpdateTitle();
    }

    private void UpdateTitle()
    {
        var name = string.IsNullOrEmpty(currentFilePath) ? "Yeni Belge" : Path.GetFileName(currentFilePath);
        this.Text = isDirty ? $"Not Defteri - {name}*" : $"Not Defteri - {name}";
    }

    // File operations
    private void NewFile(object? sender, EventArgs e)
    {
        if (!ConfirmDiscardChanges()) return;
        editor.Clear();
        currentFilePath = null;
        isDirty = false;
        statusLabel.Text = "Yeni belge";
        UpdateTitle();
    }

    private void OpenFile(object? sender, EventArgs e)
    {
        if (!ConfirmDiscardChanges()) return;
        if (openFileDialog1.ShowDialog() == DialogResult.OK)
        {
            try
            {
                var text = File.ReadAllText(openFileDialog1.FileName);
                editor.Text = text;
                currentFilePath = openFileDialog1.FileName;
                isDirty = false;
                statusLabel.Text = $"Açıldı: {currentFilePath}";
                UpdateTitle();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya okunamadı:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void SaveFile(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(currentFilePath))
        {
            SaveFileAs(sender, e);
            return;
        }
        TryWriteTo(currentFilePath);
    }

    private void SaveFileAs(object? sender, EventArgs e)
    {
        if (saveFileDialog1.ShowDialog() == DialogResult.OK)
        {
            TryWriteTo(saveFileDialog1.FileName);
        }
    }

    private void ExitApp(object? sender, EventArgs e)
    {
        if (!ConfirmDiscardChanges()) return;
        Close();
    }

    private bool ConfirmDiscardChanges()
    {
        if (!isDirty) return true;
        var result = MessageBox.Show("Kaydedilmemiş değişiklikler var. Devam etmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        return result == DialogResult.Yes;
    }

    private void TryWriteTo(string path)
    {
        try
        {
            File.WriteAllText(path, editor.Text);
            currentFilePath = path;
            isDirty = false;
            statusLabel.Text = $"Kaydedildi: {currentFilePath}";
            UpdateTitle();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Dosya yazılamadı:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Edit operations
    private void CutText(object? sender, EventArgs e) => editor.Cut();
    private void CopyText(object? sender, EventArgs e) => editor.Copy();
    private void PasteText(object? sender, EventArgs e) => editor.Paste();
    private void SelectAllText(object? sender, EventArgs e) => editor.SelectAll();

    // Format operations
    private void ToggleWordWrap(object? sender, EventArgs e)
    {
        editor.WordWrap = wordWrapMenuItem.Checked;
        statusLabel.Text = editor.WordWrap ? "Sözcük kaydırma: Açık" : "Sözcük kaydırma: Kapalı";
    }

    private void ChangeFont(object? sender, EventArgs e)
    {
        fontDialog1.Font = editor.Font;
        if (fontDialog1.ShowDialog() == DialogResult.OK)
        {
            editor.Font = fontDialog1.Font;
        }
    }

    private void EditorTextChanged(object? sender, EventArgs e)
    {
        isDirty = true;
        statusLabel.Text = $"Karakter: {editor.TextLength}";
        UpdateTitle();
    }
}
