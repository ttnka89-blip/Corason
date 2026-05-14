using Corason.DataAccess;
using Corason.Logic;
using Corason.Models;

namespace Corason.UI;

public class MainForm : Form
{
    private readonly User _currentUser;
    private readonly JsonDocumentRepository _documentRepository;
    private readonly LogRepository _logRepository;
    private readonly DataGridView _grid = new() { Dock = DockStyle.Top, Height = 260, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private readonly TextBox _searchBox = new() { Left = 20, Top = 280, Width = 220 };
    private readonly TextBox _detailsBox = new() { Left = 20, Top = 350, Width = 740, Height = 210, Multiline = true, ScrollBars = ScrollBars.Both, Font = new Font("Consolas", 10) };
    private readonly Stack<string> _actionHistory = new();

    private List<JsonDocument> _documents = new();

    public MainForm(User currentUser, JsonDocumentRepository documentRepository, LogRepository logRepository)
    {
        _currentUser = currentUser;
        _documentRepository = documentRepository;
        _logRepository = logRepository;

        Text = $"Corason - JSON Analysis System ({_currentUser.Username}, {_currentUser.Role})";
        Width = 820;
        Height = 640;
        StartPosition = FormStartPosition.CenterScreen;

        Controls.Add(_grid);
        Controls.Add(_searchBox);
        Controls.Add(_detailsBox);

        var addButton = MakeButton("Add", 260, 278, AddButton_Click);
        var editButton = MakeButton("Edit", 340, 278, EditButton_Click);
        var deleteButton = MakeButton("Delete", 420, 278, DeleteButton_Click);
        var searchButton = MakeButton("Search", 500, 278, SearchButton_Click);
        var sortButton = MakeButton("QuickSort", 590, 278, SortButton_Click);
        var analyzeButton = MakeButton("Analyze", 20, 315, AnalyzeButton_Click);
        var reportButton = MakeButton("Export report", 110, 315, ReportButton_Click);
        var historyButton = MakeButton("History", 230, 315, HistoryButton_Click);
        var refreshButton = MakeButton("Refresh", 320, 315, (_, _) => LoadDocuments());

        if (_currentUser.Role != UserRole.Admin)
        {
            editButton.Enabled = false;
            deleteButton.Enabled = false;
        }

        LoadDocuments();
    }

    private Button MakeButton(string text, int left, int top, EventHandler handler)
    {
        var button = new Button { Text = text, Left = left, Top = top, Width = 100 };
        button.Click += handler;
        Controls.Add(button);
        return button;
    }

    private void LoadDocuments()
    {
        _documents = _documentRepository.GetAll();
        _grid.DataSource = null;
        _grid.DataSource = _documents.Select(d => new
        {
            d.Id,
            d.Name,
            d.Category,
            d.Priority,
            d.CreatedAt,
            d.UpdatedAt
        }).ToList();
    }

    private JsonDocument? GetSelectedDocument()
    {
        if (_grid.CurrentRow is null) return null;
        var id = Convert.ToInt32(_grid.CurrentRow.Cells["Id"].Value);
        return _documents.FirstOrDefault(d => d.Id == id);
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        using var form = new EditJsonForm();
        if (form.ShowDialog() != DialogResult.OK) return;
        _documentRepository.Add(form.Document);
        Log($"added JSON document '{form.Document.Name}'");
        LoadDocuments();
    }

    private void EditButton_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedDocument();
        if (selected is null) return;
        using var form = new EditJsonForm(selected);
        if (form.ShowDialog() != DialogResult.OK) return;
        _documentRepository.Update(form.Document);
        Log($"edited JSON document ID {form.Document.Id}");
        LoadDocuments();
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedDocument();
        if (selected is null) return;
        if (MessageBox.Show("Delete selected document?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        _documentRepository.Delete(selected.Id);
        Log($"deleted JSON document ID {selected.Id}");
        LoadDocuments();
    }

    private void SearchButton_Click(object? sender, EventArgs e)
    {
        var query = _searchBox.Text.Trim();
        var searchService = new SearchService();

        if (int.TryParse(query, out var id))
        {
            var found = searchService.BinarySearchById(_documents.ToList(), id);
            _grid.DataSource = found is null ? new List<JsonDocument>() : new List<JsonDocument> { found };
            Log($"searched by ID {id}");
            return;
        }

        var result = searchService.FuzzySearchByName(_documents, query);
        _grid.DataSource = result.Select(d => new { d.Id, d.Name, d.Category, d.Priority, d.CreatedAt, d.UpdatedAt }).ToList();
        Log($"fuzzy searched '{query}'");
    }

    private void SortButton_Click(object? sender, EventArgs e)
    {
        var sortService = new SortService();
        sortService.QuickSortByCategoryAndPriority(_documents);
        _grid.DataSource = _documents.Select(d => new { d.Id, d.Name, d.Category, d.Priority, d.CreatedAt, d.UpdatedAt }).ToList();
        Log("sorted documents by category and priority using QuickSort");
    }

    private void AnalyzeButton_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedDocument();
        if (selected is null) return;
        try
        {
            var analyzer = new JsonAnalysisService();
            var result = analyzer.Analyze(selected.Content);
            _detailsBox.Text = result.ToString();
            Log($"analyzed JSON document ID {selected.Id}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Analysis error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ReportButton_Click(object? sender, EventArgs e)
    {
        try
        {
            var path = "report.txt";
            new ReportService().ExportReport(path, _documents);
            Log("exported analytical report");
            MessageBox.Show($"Report saved to {Path.GetFullPath(path)}", "Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Report error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HistoryButton_Click(object? sender, EventArgs e)
    {
        _detailsBox.Text = string.Join(Environment.NewLine, _actionHistory.ToArray());
    }

    private void Log(string action)
    {
        _actionHistory.Push($"{DateTime.Now:HH:mm:ss} - {action}");
        _logRepository.Write(new LogEntry { Username = _currentUser.Username, Action = action });
    }
}
