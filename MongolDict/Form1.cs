using System.Data;

namespace MongolDict;

public partial class Form1 : Form
{
    // Хайлт
    readonly TextBox txtSearch = new() { Location = new Point(10, 10), Width = 560 };

    // Хүснэгт ба санасан үгийн жагсаалт
    readonly DataGridView dgvWords = new()
    {
        Location = new Point(10, 45),
        Size = new Size(560, 330),
        Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom,
        ReadOnly = true,
        AllowUserToAddRows = false,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        RowHeadersVisible = false,
        BackgroundColor = Color.White,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    readonly ListBox lstRemembered = new()
    {
        Location = new Point(580, 45),
        Size = new Size(230, 330),
        Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom
    };
    readonly Label lblRememberedTitle = new()
    {
        Text = "Санасан үг",
        Location = new Point(580, 15),
        AutoSize = true,
        Anchor = AnchorStyles.Top | AnchorStyles.Right
    };

    // Оруулах талбарууд
    readonly TextBox txtEn = new() { Width = 190 };
    readonly TextBox txtMn = new() { Width = 190 };
    readonly TextBox txtRu = new() { Width = 190 };

    // Товчнууд
    readonly Button btnAdd = new() { Text = "Нэмэх", Width = 80, Height = 34 };
    readonly Button btnEdit = new() { Text = "Засах", Width = 80, Height = 34 };
    readonly Button btnDelete = new() { Text = "Устгах", Width = 80, Height = 34 };
    readonly Button btnClear = new() { Text = "Цэвэрлэ", Width = 80, Height = 34 };
    readonly Button btnRemember = new() { Text = "Санах", Width = 110, Height = 34 };
    readonly Button btnAbout = new() { Text = "Тухай", Width = 110, Height = 34 };

    readonly Label lblStatus = new() { AutoSize = true };

    public Form1()
    {
        InitializeComponent();
        Db.Init();
        BuildUi();
        WireEvents();

        LoadRemembered();
        LoadWords();
    }

    // ---------- Дизайн ----------
    void BuildUi()
    {
        AutoScaleMode = AutoScaleMode.None;
        Text = "MongolDict - Толь бичиг";
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(830, 550);
        MinimumSize = new Size(830, 550);
        StartPosition = FormStartPosition.CenterScreen;

        int labelsY = 390, inputsY = 415, buttonsY = 455, statusY = 510;

        PlaceInput("Англи:", txtEn, 10, labelsY, inputsY);
        PlaceInput("Монгол:", txtMn, 215, labelsY, inputsY);
        PlaceInput("Орос:", txtRu, 420, labelsY, inputsY);

        btnAdd.Location = new Point(10, buttonsY);
        btnEdit.Location = new Point(100, buttonsY);
        btnDelete.Location = new Point(190, buttonsY);
        btnClear.Location = new Point(280, buttonsY);
        btnRemember.Location = new Point(580, buttonsY);
        btnAbout.Location = new Point(700, buttonsY);
        lblStatus.Location = new Point(10, statusY);

        foreach (Control c in new Control[] { txtEn, txtMn, txtRu, btnAdd, btnEdit, btnDelete,
                                              btnClear, lblStatus })
            c.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRemember.Anchor = btnAbout.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        Controls.AddRange(new Control[]
        {
            txtSearch, dgvWords, lstRemembered, lblRememberedTitle,
            txtEn, txtMn, txtRu, btnAdd, btnEdit, btnDelete, btnClear,
            btnRemember, btnAbout, lblStatus
        });
    }

    void PlaceInput(string caption, TextBox box, int x, int labelY, int inputY)
    {
        var lbl = new Label
        {
            Text = caption,
            Location = new Point(x, labelY),
            AutoSize = true,
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left
        };
        box.Location = new Point(x, inputY);
        Controls.Add(lbl);
    }

    void WireEvents()
    {
        txtSearch.TextChanged += (s, e) => LoadWords();
        dgvWords.SelectionChanged += (s, e) => FillInputs();
        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;
        btnClear.Click += (s, e) => ClearInputs();
        btnRemember.Click += BtnRemember_Click;
        btnAbout.Click += BtnAbout_Click;
    }

    // ---------- Логик ----------
    int? SelectedId => dgvWords.CurrentRow == null ? null
        : Convert.ToInt32(dgvWords.CurrentRow.Cells["Id"].Value);

    void LoadWords()
    {
        dgvWords.DataSource = Db.Search(txtSearch.Text.Trim(), "Бүгд");
        dgvWords.Columns["Id"]!.Visible = false;
        dgvWords.Columns["No"]!.HeaderText = "№";
        dgvWords.Columns["En"]!.HeaderText = "Англи";
        dgvWords.Columns["Mn"]!.HeaderText = "Монгол";
        dgvWords.Columns["Ru"]!.HeaderText = "Орос";
        dgvWords.Columns["No"]!.FillWeight = 20;
        UpdateStatus();
    }

    void LoadRemembered()
    {
        lstRemembered.DataSource = Db.GetRemembered();
        lstRemembered.DisplayMember = "Text";
        lstRemembered.ValueMember = "Id";
        UpdateStatus();
    }

    void UpdateStatus() =>
        lblStatus.Text = $"Нийт: {dgvWords.Rows.Count} үг · Санасан: {lstRemembered.Items.Count}";

    void FillInputs()
    {
        if (dgvWords.CurrentRow == null) return;
        txtEn.Text = dgvWords.CurrentRow.Cells["En"].Value?.ToString();
        txtMn.Text = dgvWords.CurrentRow.Cells["Mn"].Value?.ToString();
        txtRu.Text = dgvWords.CurrentRow.Cells["Ru"].Value?.ToString();
    }

    void ClearInputs()
    {
        txtEn.Clear(); txtMn.Clear(); txtRu.Clear();
        txtEn.Focus();
    }

    bool InputsValid()
    {
        if (string.IsNullOrWhiteSpace(txtEn.Text) ||
            string.IsNullOrWhiteSpace(txtMn.Text) ||
            string.IsNullOrWhiteSpace(txtRu.Text))
        {
            MessageBox.Show("Гурван талбарыг бүгдийг нь бөглөнө үү.");
            return false;
        }
        return true;
    }

    void BtnAdd_Click(object? s, EventArgs e)
    {
        if (!InputsValid()) return;
        Db.Add(txtEn.Text.Trim(), txtMn.Text.Trim(), txtRu.Text.Trim());
        LoadWords();
        ClearInputs();
    }

    void BtnEdit_Click(object? s, EventArgs e)
    {
        if (SelectedId is not int id || !InputsValid()) return;
        Db.Update(id, txtEn.Text.Trim(), txtMn.Text.Trim(), txtRu.Text.Trim());
        LoadWords();
        LoadRemembered();
    }

    void BtnDelete_Click(object? s, EventArgs e)
    {
        if (SelectedId is not int id) return;
        if (MessageBox.Show("Энэ үгийг устгах уу?", "Баталгаажуулалт",
            MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        Db.Delete(id);
        LoadWords();
        LoadRemembered();
    }

    void BtnRemember_Click(object? s, EventArgs e)
    {
        if (SelectedId is not int id) return;
        Db.Remember(id);
        LoadRemembered();
    }

    void BtnAbout_Click(object? s, EventArgs e)
    {
        MessageBox.Show(
            "MongolDict v1.0\n\n" +
            "Оюутан: <Мөнхжин М.IT24D019>\n" +
            "Багш: <Дашдэмбэрэл>",
            "Тухай");
    }
}