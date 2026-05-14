using Corason.Logic;
using Corason.Models;

namespace Corason.UI;

public class EditJsonForm : Form
{
    private readonly TextBox _nameBox = new() { Left = 110, Top = 20, Width = 320 };
    private readonly TextBox _categoryBox = new() { Left = 110, Top = 55, Width = 320 };
    private readonly NumericUpDown _priorityBox = new() { Left = 110, Top = 90, Width = 120, Minimum = 0, Maximum = 100 };
    private readonly TextBox _contentBox = new() { Left = 20, Top = 145, Width = 540, Height = 260, Multiline = true, ScrollBars = ScrollBars.Both, Font = new Font("Consolas", 10) };
    private readonly ValidationService _validationService = new();

    public JsonDocument Document { get; private set; }

    public EditJsonForm(JsonDocument? document = null)
    {
        Document = document is null
            ? new JsonDocument()
            : new JsonDocument
            {
                Id = document.Id,
                Name = document.Name,
                Category = document.Category,
                Content = document.Content,
                CreatedAt = document.CreatedAt,
                UpdatedAt = document.UpdatedAt,
                Priority = document.Priority
            };

        Text = document is null ? "Add JSON document" : "Edit JSON document";
        Width = 600;
        Height = 500;
        StartPosition = FormStartPosition.CenterParent;

        Controls.Add(new Label { Text = "Name:", Left = 20, Top = 23, Width = 80 });
        Controls.Add(_nameBox);
        Controls.Add(new Label { Text = "Category:", Left = 20, Top = 58, Width = 80 });
        Controls.Add(_categoryBox);
        Controls.Add(new Label { Text = "Priority:", Left = 20, Top = 93, Width = 80 });
        Controls.Add(_priorityBox);
        Controls.Add(new Label { Text = "JSON content:", Left = 20, Top = 122, Width = 120 });
        Controls.Add(_contentBox);

        var saveButton = new Button { Text = "Save", Left = 380, Top = 420, Width = 80 };
        var cancelButton = new Button { Text = "Cancel", Left = 480, Top = 420, Width = 80 };
        saveButton.Click += SaveButton_Click;
        cancelButton.Click += (_, _) => DialogResult = DialogResult.Cancel;
        Controls.Add(saveButton);
        Controls.Add(cancelButton);

        _nameBox.Text = Document.Name;
        _categoryBox.Text = Document.Category;
        _priorityBox.Value = Document.Priority;
        _contentBox.Text = Document.Content;
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        Document.Name = _nameBox.Text.Trim();
        Document.Category = _categoryBox.Text.Trim();
        Document.Priority = (int)_priorityBox.Value;
        Document.Content = _contentBox.Text.Trim();

        var error = _validationService.ValidateDocument(Document);
        if (error is not null)
        {
            MessageBox.Show(error, "Validation error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
