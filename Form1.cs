using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LAB11;

public partial class Form1 : Form
{
    private readonly Dictionary<string, string> notes = new()
    {
        ["Покупки"] = "Молоко\r\nХлеб\r\nФрукты",
        ["Учёба"] = "Подготовить домашнее задание.",
        ["Идеи"] = "Записать новые идеи."
    };

    private readonly Panel headerPanel = new();
    private readonly Panel statusPanel = new();
    private readonly Label headerLabel = new();
    private readonly Label statusLabel = new();
    private readonly TabControl tabControl = new();
    private readonly TabPage notesTab = new();
    private readonly TabPage aboutTab = new();
    private readonly SplitContainer notesSplit = new();
    private readonly ListBox notesList = new();
    private readonly TextBox noteTextBox = new();

    public Form1()
    {
        InitializeComponent();
        BuildInterface();
    }

    private void BuildInterface()
    {
        headerPanel.Name = "panelHeader";
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Height = 64;
        headerPanel.Padding = new Padding(12, 8, 12, 8);
        headerPanel.BackColor = Color.LightSteelBlue;

        headerLabel.Name = "labelHeader";
        headerLabel.Text = "МОИ ЗАМЕТКИ";
        headerLabel.Dock = DockStyle.Fill;
        headerLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        headerLabel.TextAlign = ContentAlignment.MiddleCenter;
        headerLabel.Font = new Font(Font.FontFamily, 12, FontStyle.Bold);
        headerPanel.Controls.Add(headerLabel);

        statusPanel.Name = "panelStatus";
        statusPanel.Dock = DockStyle.Bottom;
        statusPanel.Height = 36;
        statusPanel.Padding = new Padding(10, 4, 10, 4);
        statusPanel.BackColor = SystemColors.ControlLight;

        statusLabel.Name = "labelStatus";
        statusLabel.Text = "Готово";
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        statusPanel.Controls.Add(statusLabel);

        tabControl.Name = "tabControlMain";
        tabControl.Dock = DockStyle.Fill;
        tabControl.Padding = new Point(12, 5);
        notesTab.Name = "tabPageNotes";
        notesTab.Text = "Заметки";
        notesTab.Padding = new Padding(8);
        aboutTab.Name = "tabPageAbout";
        aboutTab.Text = "О программе";
        aboutTab.Padding = new Padding(8);
        tabControl.TabPages.Add(notesTab);
        tabControl.TabPages.Add(aboutTab);

        BuildNotesTab();
        BuildAboutTab();

        Controls.Add(tabControl);
        Controls.Add(statusPanel);
        Controls.Add(headerPanel);

        notesList.SelectedIndexChanged += NotesList_SelectedIndexChanged;
        notesList.SelectedIndex = 0;
        SetStatus("Готово");
    }

    private void BuildNotesTab()
    {
        notesSplit.Name = "splitContainerNotes";
        notesSplit.Dock = DockStyle.Fill;
        notesSplit.Orientation = Orientation.Vertical;
        notesSplit.Size = new Size(1000, 550);
        notesSplit.Panel1MinSize = 190;
        notesSplit.Panel2MinSize = 400;
        notesSplit.Margin = new Padding(8);
        notesSplit.SplitterDistance = 250;
        var listGroup = new GroupBox
        {
            Name = "groupBoxNotes",
            Text = "Список заметок",
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
            Margin = new Padding(6)
        };

        notesList.Name = "listBoxNotes";
        notesList.Dock = DockStyle.Fill;
        notesList.IntegralHeight = false;
        notesList.Margin = new Padding(6);
        notesList.Items.AddRange(new object[] { "Покупки", "Учёба", "Идеи" });
        listGroup.Controls.Add(notesList);
        notesSplit.Panel1.Controls.Add(listGroup);

        var editorGroup = new GroupBox
        {
            Name = "groupBoxEditor",
            Text = "Редактор заметки",
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
            Margin = new Padding(6)
        };

        var editorLayout = new TableLayoutPanel
        {
            Name = "tableLayoutEditor",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(6),
            Margin = new Padding(6)
        };
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        var editorLabel = new Label
        {
            Name = "labelEditor",
            Text = "Текст заметки",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(4, 6, 4, 4)
        };

        noteTextBox.Name = "textBoxNote";
        noteTextBox.Multiline = true;
        noteTextBox.AcceptsReturn = true;
        noteTextBox.WordWrap = true;
        noteTextBox.ScrollBars = ScrollBars.Vertical;
        noteTextBox.Dock = DockStyle.Fill;
        noteTextBox.Margin = new Padding(4, 2, 4, 8);

        var actions = new FlowLayoutPanel
        {
            Name = "flowLayoutButtons",
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 4, 0, 0),
            Margin = new Padding(2)
        };

        var saveButton = new Button
        {
            Name = "buttonSave",
            Text = "Сохранить",
            AutoSize = true,
            MinimumSize = new Size(120, 32),
            Margin = new Padding(6)
        };
        saveButton.Click += SaveButton_Click;

        var clearButton = new Button
        {
            Name = "buttonClear",
            Text = "Очистить",
            AutoSize = true,
            MinimumSize = new Size(120, 32),
            Margin = new Padding(6)
        };
        clearButton.Click += ClearButton_Click;

        actions.Controls.Add(saveButton);
        actions.Controls.Add(clearButton);
        editorLayout.Controls.Add(editorLabel, 0, 0);
        editorLayout.Controls.Add(noteTextBox, 0, 1);
        editorLayout.Controls.Add(actions, 0, 2);
        editorGroup.Controls.Add(editorLayout);
        notesSplit.Panel2.Controls.Add(editorGroup);
        notesTab.Controls.Add(notesSplit);
    }

    private void BuildAboutTab()
    {
        var contentPanel = new Panel
        {
            Name = "panelAbout",
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = new Padding(24),
            BackColor = SystemColors.Window
        };

        var content = new TableLayoutPanel
        {
            Name = "tableLayoutAbout",
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(8)
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var title = new Label
        {
            Text = "О приложении «Мои заметки»",
            AutoSize = true,
            Font = new Font(Font.FontFamily, 14, FontStyle.Bold),
            Margin = new Padding(4, 8, 4, 12)
        };
        var description = new Label
        {
            Text = "Простое приложение для просмотра, редактирования и сохранения заметок.",
            AutoSize = true,
            MaximumSize = new Size(760, 0),
            Margin = new Padding(4, 4, 4, 12)
        };
        var author = new Label
        {
            Text = "Разработчик: Ярошевский Ярослав",
            AutoSize = true,
            Margin = new Padding(4)
        };

        content.Controls.Add(title, 0, 0);
        content.Controls.Add(description, 0, 1);
        content.Controls.Add(author, 0, 2);
        contentPanel.Controls.Add(content);
        aboutTab.Controls.Add(contentPanel);
    }

    private void NotesList_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (notesList.SelectedItem is not string title)
        {
            noteTextBox.Clear();
            return;
        }

        noteTextBox.Text = notes.TryGetValue(title, out var savedText) ? savedText : string.Empty;
        SetStatus($"Открыта заметка «{title}»");
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        if (notesList.SelectedItem is not string title)
        {
            SetStatus("Сначала выберите заметку");
            return;
        }

        notes[title] = noteTextBox.Text;
        SetStatus("Заметка сохранена");
    }

    private void ClearButton_Click(object? sender, EventArgs e)
    {
        noteTextBox.Clear();
        SetStatus("Содержимое заметки очищено");
        noteTextBox.Focus();
    }

    private void SetStatus(string message)
    {
        statusLabel.Text = message;
    }
}
