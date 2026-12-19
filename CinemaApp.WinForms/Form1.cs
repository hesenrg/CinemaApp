using System.Drawing.Drawing2D;
using CinemaApp.BLL;
using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Services;

namespace CinemaApp.WinForms;

public partial class Form1 : Form
{
    private readonly MovieService _movieService;
    private readonly SessionService _sessionService;
    private readonly TicketService _ticketService;
    private readonly ReportService _reportService;

    private record ThemePalette(
        string Name,
        Color BgGrad1, Color BgGrad2,
        Color SidebarBg, Color CardBg, Color InputBg,
        Color Primary, Color Gold, Color Green, Color Red, Color Orange,
        Color TextMain, Color TextSub);

    private static readonly ThemePalette[] Themes =
    {
        new("Royal Velvet (Bənövşəyi-Bordo)",
            Color.FromArgb(28, 14, 44), Color.FromArgb(58, 18, 52),
            Color.FromArgb(22, 10, 36), Color.FromArgb(42, 22, 62), Color.FromArgb(58, 32, 82),
            Color.FromArgb(168, 85, 247), Color.FromArgb(251, 191, 36), Color.FromArgb(16, 185, 129),
            Color.FromArgb(244, 63, 94), Color.FromArgb(249, 115, 22),
            Color.FromArgb(250, 245, 255), Color.FromArgb(216, 180, 254)),

        new("Emerald Cinema (Zümrüd-Qızılı)",
            Color.FromArgb(10, 32, 28), Color.FromArgb(18, 54, 46),
            Color.FromArgb(8, 24, 21), Color.FromArgb(17, 46, 40), Color.FromArgb(26, 66, 58),
            Color.FromArgb(20, 184, 166), Color.FromArgb(250, 204, 21), Color.FromArgb(34, 197, 94),
            Color.FromArgb(239, 68, 68), Color.FromArgb(245, 158, 11),
            Color.FromArgb(240, 253, 250), Color.FromArgb(153, 246, 228)),

        new("Warm Sunset (Narıncı-Karamel)",
            Color.FromArgb(38, 20, 18), Color.FromArgb(68, 30, 24),
            Color.FromArgb(28, 14, 13), Color.FromArgb(54, 28, 24), Color.FromArgb(74, 38, 32),
            Color.FromArgb(249, 115, 22), Color.FromArgb(253, 224, 71), Color.FromArgb(34, 197, 94),
            Color.FromArgb(225, 29, 72), Color.FromArgb(234, 88, 12),
            Color.FromArgb(255, 247, 237), Color.FromArgb(254, 215, 170))
    };

    private int _themeIndex = 0;
    private ThemePalette CurrentTheme => Themes[_themeIndex];
    private int _activePageIndex = 0;

    private Panel _headerPanel = null!;
    private Panel _sidebarPanel = null!;
    private Panel _contentHost = null!;
    private readonly List<Panel> _pages = new();
    private readonly List<Button> _navButtons = new();
    private Label _lblTopStats = null!;
    private Button _btnSwitchTheme = null!;

    private DataGridView _dgvMovies = null!;
    private TextBox _txtMovieTitle = null!, _txtMovieGenre = null!, _txtSearchMovie = null!;
    private NumericUpDown _numMovieDuration = null!;
    private ComboBox _cmbMovieAge = null!;

    private DataGridView _dgvSessions = null!;
    private ComboBox _cmbSessionMovie = null!, _cmbSessionHall = null!;
    private DateTimePicker _dtpSessionStart = null!;
    private NumericUpDown _numSessionPrice = null!;
    private CheckBox _chkOnlyToday = null!;

    private ComboBox _cmbTicketSession = null!;
    private Label _lblSessionInfo = null!;
    private Panel _pnlSeats = null!;
    private TextBox _txtCustomerName = null!;
    private NumericUpDown _numCustomerAge = null!;
    private Label _lblSelectedSeat = null!;
    private DataGridView _dgvTickets = null!;
    private int _selectedRow = 0;
    private int _selectedSeat = 0;

    private DataGridView _dgvRevenue = null!, _dgvOccupancy = null!;
    private Label _lblTotalRevenue = null!, _lblTotalTickets = null!;

    public Form1()
    {
        var factory = new RepositoryFactory(StorageType.File);
        _movieService = new MovieService(factory);
        _sessionService = new SessionService(factory);
        _ticketService = new TicketService(factory);
        _reportService = new ReportService(factory);

        BuildUI();
        SwitchPage(0);
        RefreshAllData();
    }

    private void BuildUI()
    {
        Controls.Clear();
        _pages.Clear();
        _navButtons.Clear();

        var t = CurrentTheme;
        Text = $"CINEMA PRO — {t.Name}";
        if (Size.Width < 1000) Size = new Size(1200, 740);
        MinimumSize = new Size(1060, 670);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = t.BgGrad1;
        ForeColor = t.TextMain;
        Font = new Font("Segoe UI", 10F);

        _headerPanel = new Panel { Dock = DockStyle.Top, Height = 68, BackColor = t.SidebarBg };
        _headerPanel.Paint += (s, e) => PaintGradient(e.Graphics, _headerPanel.ClientRectangle, t.SidebarBg, t.CardBg, 0f);

        var lblLogo = new Label
        {
            Text = "🎭  CINEMA PRO",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = t.Gold,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(22, 18)
        };

        _btnSwitchTheme = CreateStyledButton("🎨 Temanı Dəyiş", 235, 17, 155, 34, t.Primary);
        _btnSwitchTheme.Click += (s, e) =>
        {
            _themeIndex = (_themeIndex + 1) % Themes.Length;
            BuildUI();
            SwitchPage(_activePageIndex);
            RefreshAllData();
        };

        _lblTopStats = new Label
        {
            Text = "",
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = t.TextSub,
            BackColor = Color.Transparent,
            AutoSize = false,
            Width = 560,
            Height = 32,
            TextAlign = ContentAlignment.MiddleRight,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(_headerPanel.Width - 585, 18)
        };

        _headerPanel.Controls.Add(lblLogo);
        _headerPanel.Controls.Add(_btnSwitchTheme);
        _headerPanel.Controls.Add(_lblTopStats);

        _sidebarPanel = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = t.SidebarBg };
        _sidebarPanel.Paint += (s, e) => PaintGradient(e.Graphics, _sidebarPanel.ClientRectangle, t.SidebarBg, t.BgGrad2, 90f);

        string[] menuTitles = { "🎞   Filmlər", "🕒   Seanslar", "🎟   Bilet Kassası", "📊   Hesabatlar" };
        for (int i = 0; i < menuTitles.Length; i++)
        {
            int idx = i;
            var btn = new Button
            {
                Text = "  " + menuTitles[i],
                Width = 192,
                Height = 48,
                Top = 22 + i * 58,
                Left = 14,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                BackColor = t.CardBg,
                ForeColor = t.TextSub,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            MakeRounded(btn, 10);
            btn.Click += (s, e) => SwitchPage(idx);
            _sidebarPanel.Controls.Add(btn);
            _navButtons.Add(btn);
        }

        var lblThemeName = new Label
        {
            Text = $"Aktiv tema:\n{t.Name}",
            ForeColor = t.Gold,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Dock = DockStyle.Bottom,
            Height = 52,
            TextAlign = ContentAlignment.MiddleCenter
        };
        _sidebarPanel.Controls.Add(lblThemeName);

        _contentHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(18) };
        _contentHost.Paint += (s, e) => PaintGradient(e.Graphics, _contentHost.ClientRectangle, t.BgGrad1, t.BgGrad2, 45f);

        _pages.Add(CreateMoviesPage());
        _pages.Add(CreateSessionsPage());
        _pages.Add(CreateTicketsPage());
        _pages.Add(CreateReportsPage());

        foreach (var p in _pages)
        {
            p.Dock = DockStyle.Fill;
            p.BackColor = Color.Transparent;
            p.Visible = false;
            _contentHost.Controls.Add(p);
        }

        Controls.Add(_contentHost);
        Controls.Add(_sidebarPanel);
        Controls.Add(_headerPanel);
    }

    private void SwitchPage(int index)
    {
        _activePageIndex = index;
        var t = CurrentTheme;
        for (int i = 0; i < _pages.Count; i++)
        {
            _pages[i].Visible = (i == index);
            _navButtons[i].BackColor = (i == index) ? t.Primary : t.CardBg;
            _navButtons[i].ForeColor = (i == index) ? Color.White : t.TextSub;
        }
        RefreshAllData();
    }

    private Panel CreateMoviesPage()
    {
        var t = CurrentTheme;
        var page = new Panel();

        var topBar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = t.CardBg };
        topBar.Controls.Add(new Label { Text = "🔍 Axtar:", Left = 16, Top = 17, Width = 75, ForeColor = t.TextMain });
        _txtSearchMovie = CreateStyledTextBox(92, 14, 240);
        _txtSearchMovie.TextChanged += (s, e) => LoadMovies(_txtSearchMovie.Text);
        topBar.Controls.Add(_txtSearchMovie);

        var btnDelete = CreateStyledButton("🗑  Seçilmiş Filmi Sil", 350, 11, 185, 34, t.Red);
        btnDelete.Click += BtnDeleteMovie_Click;
        topBar.Controls.Add(btnDelete);

        var rightCard = new Panel { Dock = DockStyle.Right, Width = 295, BackColor = t.CardBg, Padding = new Padding(16) };
        rightCard.Controls.Add(new Label { Text = "➕ Yeni Film Əlavə Et", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = t.Gold, Top = 14, Left = 16, Width = 260 });

        rightCard.Controls.Add(CreateFieldLabel("Filmin adı:", 58));
        _txtMovieTitle = CreateStyledTextBox(16, 82, 260);
        rightCard.Controls.Add(_txtMovieTitle);

        rightCard.Controls.Add(CreateFieldLabel("Janr:", 124));
        _txtMovieGenre = CreateStyledTextBox(16, 148, 260);
        rightCard.Controls.Add(_txtMovieGenre);

        rightCard.Controls.Add(CreateFieldLabel("Müddət (dəq):", 190));
        _numMovieDuration = CreateStyledNumeric(16, 214, 260, 30, 300, 120);
        rightCard.Controls.Add(_numMovieDuration);

        rightCard.Controls.Add(CreateFieldLabel("Yaş həddi:", 256));
        _cmbMovieAge = CreateStyledCombo(16, 280, 260);
        _cmbMovieAge.Items.AddRange(new object[] { 0, 6, 12, 16, 18 });
        _cmbMovieAge.SelectedIndex = 0;
        rightCard.Controls.Add(_cmbMovieAge);

        var btnAdd = CreateStyledButton("✔  Filmi Yadda Saxla", 16, 336, 260, 42, t.Green);
        btnAdd.Click += BtnAddMovie_Click;
        rightCard.Controls.Add(btnAdd);

        var gridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 14, 14, 0), BackColor = Color.Transparent };
        _dgvMovies = CreateThemedGrid();
        gridWrap.Controls.Add(_dgvMovies);

        page.Controls.Add(gridWrap);
        page.Controls.Add(rightCard);
        page.Controls.Add(topBar);
        return page;
    }

    private Panel CreateSessionsPage()
    {
        var t = CurrentTheme;
        var page = new Panel();

        var topBar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = t.CardBg };
        _chkOnlyToday = new CheckBox
        {
            Text = "📅 Yalnız bugünkü seansları göstər",
            Left = 16,
            Top = 16,
            Width = 265,
            ForeColor = t.TextMain,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };
        _chkOnlyToday.CheckedChanged += (s, e) => LoadSessions();
        topBar.Controls.Add(_chkOnlyToday);

        var btnDelete = CreateStyledButton("🗑  Seçilmiş Seansı Sil", 300, 11, 190, 34, t.Red);
        btnDelete.Click += BtnDeleteSession_Click;
        topBar.Controls.Add(btnDelete);

        var rightCard = new Panel { Dock = DockStyle.Right, Width = 295, BackColor = t.CardBg, Padding = new Padding(16) };
        rightCard.Controls.Add(new Label { Text = "➕ Yeni Seans Planla", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = t.Gold, Top = 14, Left = 16, Width = 260 });

        rightCard.Controls.Add(CreateFieldLabel("Film seçin:", 58));
        _cmbSessionMovie = CreateStyledCombo(16, 82, 260);
        _cmbSessionMovie.DisplayMember = "Title";
        _cmbSessionMovie.ValueMember = "Id";
        rightCard.Controls.Add(_cmbSessionMovie);

        rightCard.Controls.Add(CreateFieldLabel("Zal (1 – 3):", 124));
        _cmbSessionHall = CreateStyledCombo(16, 148, 260);
        _cmbSessionHall.Items.AddRange(new object[] { 1, 2, 3 });
        _cmbSessionHall.SelectedIndex = 0;
        rightCard.Controls.Add(_cmbSessionHall);

        rightCard.Controls.Add(CreateFieldLabel("Başlama tarixi və saatı:", 190));
        _dtpSessionStart = new DateTimePicker
        {
            Top = 214,
            Left = 16,
            Width = 260,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd.MM.yyyy HH:mm",
            Value = DateTime.Now.AddHours(2)
        };
        rightCard.Controls.Add(_dtpSessionStart);

        rightCard.Controls.Add(CreateFieldLabel("Bilet qiyməti (AZN):", 256));
        _numSessionPrice = CreateStyledNumeric(16, 280, 260, 1, 500, 8);
        _numSessionPrice.DecimalPlaces = 2;
        rightCard.Controls.Add(_numSessionPrice);

        var btnAdd = CreateStyledButton("✔  Seans Yarat", 16, 336, 260, 42, t.Green);
        btnAdd.Click += BtnAddSession_Click;
        rightCard.Controls.Add(btnAdd);

        var gridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 14, 14, 0), BackColor = Color.Transparent };
        _dgvSessions = CreateThemedGrid();
        gridWrap.Controls.Add(_dgvSessions);

        page.Controls.Add(gridWrap);
        page.Controls.Add(rightCard);
        page.Controls.Add(topBar);
        return page;
    }

    private Panel CreateTicketsPage()
    {
        var t = CurrentTheme;
        var page = new Panel();

        var topBar = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = t.CardBg };
        topBar.Controls.Add(new Label { Text = "🎬 Seans:", Left = 16, Top = 18, Width = 75, ForeColor = t.Gold, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold) });
        _cmbTicketSession = CreateStyledCombo(95, 14, 390);
        _cmbTicketSession.SelectedIndexChanged += (s, e) => RefreshSeatMapAndTickets();
        topBar.Controls.Add(_cmbTicketSession);

        _lblSessionInfo = new Label
        {
            Left = 500,
            Top = 18,
            Width = 420,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = t.Green
        };
        topBar.Controls.Add(_lblSessionInfo);

        var leftCard = new Panel { Dock = DockStyle.Left, Width = 500, BackColor = t.CardBg, Padding = new Padding(12) };

        var lblScreen = new Label
        {
            Text = "✨   E  K  R  A  N   ✨",
            Top = 12,
            Left = 45,
            Width = 405,
            Height = 28,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = t.Gold,
            ForeColor = Color.Black,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };
        leftCard.Controls.Add(lblScreen);

        _pnlSeats = new Panel { Top = 50, Left = 35, Width = 430, Height = 245 };
        leftCard.Controls.Add(_pnlSeats);

        var legendPanel = new Panel { Top = 298, Left = 45, Width = 410, Height = 26 };
        legendPanel.Controls.Add(CreateLegendBadge("Boş yer", t.Green, 0));
        legendPanel.Controls.Add(CreateLegendBadge("Seçilib", t.Primary, 130));
        legendPanel.Controls.Add(CreateLegendBadge("Satılıb", t.Red, 260));
        leftCard.Controls.Add(legendPanel);

        var sellCard = new Panel { Top = 332, Left = 20, Width = 455, Height = 235, BackColor = t.InputBg, Padding = new Padding(14) };
        _lblSelectedSeat = new Label
        {
            Text = "💺 Oturacaq: Xəritədən yaşıl yerə klikləyin",
            Top = 14,
            Left = 16,
            Width = 420,
            ForeColor = t.Gold,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold)
        };
        sellCard.Controls.Add(_lblSelectedSeat);

        sellCard.Controls.Add(CreateFieldLabel("Müştərinin adı:", 52));
        _txtCustomerName = CreateStyledTextBox(150, 49, 280);
        _txtCustomerName.BackColor = t.CardBg;
        sellCard.Controls.Add(_txtCustomerName);

        sellCard.Controls.Add(CreateFieldLabel("Müştərinin yaşı:", 94));
        _numCustomerAge = CreateStyledNumeric(150, 91, 110, 1, 120, 18);
        _numCustomerAge.BackColor = t.CardBg;
        sellCard.Controls.Add(_numCustomerAge);

        var btnSell = CreateStyledButton("🎟  Bileti Sat və Qəbz Çıxar", 16, 145, 415, 44, t.Primary);
        btnSell.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnSell.Click += BtnSellTicket_Click;
        sellCard.Controls.Add(btnSell);

        leftCard.Controls.Add(sellCard);

        var rightWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 14, 0, 0), BackColor = Color.Transparent };
        var rightHeader = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = t.CardBg };
        rightHeader.Controls.Add(new Label
        {
            Text = "📋 Bu seansa satılmış biletlər",
            Top = 13,
            Left = 12,
            Width = 220,
            ForeColor = t.TextMain,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        });

        var btnRefund = CreateStyledButton("↩  Bileti Qaytar", 240, 7, 165, 32, t.Orange);
        btnRefund.Click += BtnRefundTicket_Click;
        rightHeader.Controls.Add(btnRefund);

        _dgvTickets = CreateThemedGrid();
        rightWrap.Controls.Add(_dgvTickets);
        rightWrap.Controls.Add(rightHeader);

        var spacer = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = Color.Transparent };
        page.Controls.Add(rightWrap);
        page.Controls.Add(leftCard);
        page.Controls.Add(spacer);
        page.Controls.Add(topBar);
        return page;
    }

    private Panel CreateReportsPage()
    {
        var t = CurrentTheme;
        var page = new Panel();

        var summaryBar = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = Color.Transparent };
        var cardMoney = new Panel { Left = 0, Top = 0, Width = 445, Height = 64, BackColor = t.CardBg };
        _lblTotalRevenue = new Label
        {
            Text = "💰 Ümumi Gəlir: 0.00 AZN",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            ForeColor = t.Green,
            TextAlign = ContentAlignment.MiddleCenter
        };
        cardMoney.Controls.Add(_lblTotalRevenue);

        var cardCount = new Panel { Left = 462, Top = 0, Width = 445, Height = 64, BackColor = t.CardBg };
        _lblTotalTickets = new Label
        {
            Text = "🎟 Satılmış Bilet: 0 ədəd",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            ForeColor = t.Gold,
            TextAlign = ContentAlignment.MiddleCenter
        };
        cardCount.Controls.Add(_lblTotalTickets);

        summaryBar.Controls.Add(cardMoney);
        summaryBar.Controls.Add(cardCount);

        var leftCard = new Panel { Dock = DockStyle.Left, Width = 450, BackColor = t.CardBg, Padding = new Padding(12) };
        leftCard.Controls.Add(new Label
        {
            Text = "🏆 Film üzrə gəlir sıralaması",
            Dock = DockStyle.Top,
            Height = 34,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = t.Gold
        });
        _dgvRevenue = CreateThemedGrid();
        leftCard.Controls.Add(_dgvRevenue);

        var rightWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 0, 0, 0), BackColor = Color.Transparent };
        var rightCard = new Panel { Dock = DockStyle.Fill, BackColor = t.CardBg, Padding = new Padding(12) };
        rightCard.Controls.Add(new Label
        {
            Text = "📈 Seansların doluluq faizi",
            Dock = DockStyle.Top,
            Height = 34,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = t.Primary
        });
        _dgvOccupancy = CreateThemedGrid();
        _dgvOccupancy.CellFormatting += DgvOccupancy_CellFormatting;
        rightCard.Controls.Add(_dgvOccupancy);
        rightWrap.Controls.Add(rightCard);

        page.Controls.Add(rightWrap);
        page.Controls.Add(leftCard);
        page.Controls.Add(summaryBar);
        return page;
    }

    private void DgvOccupancy_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        var t = CurrentTheme;
        if (_dgvOccupancy.Columns[e.ColumnIndex].Name == "Doluluq" && e.Value != null)
        {
            string val = e.Value.ToString()!.Replace("%", "");
            if (int.TryParse(val, out int pct))
            {
                e.CellStyle!.ForeColor = pct >= 50 ? t.Green : (pct > 0 ? t.Gold : t.Red);
                e.CellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }
        }
    }

    private void BtnAddMovie_Click(object? sender, EventArgs e)
    {
        RunSafely(() =>
        {
            _movieService.Add(new MovieDto
            {
                Title = _txtMovieTitle.Text,
                Genre = _txtMovieGenre.Text,
                DurationMinutes = (int)_numMovieDuration.Value,
                AgeLimit = Convert.ToInt32(_cmbMovieAge.SelectedItem ?? 0)
            });
            _txtMovieTitle.Clear();
            _txtMovieGenre.Clear();
            RefreshAllData();
            MessageBox.Show("Film uğurla əlavə olundu!", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void BtnDeleteMovie_Click(object? sender, EventArgs e)
    {
        if (_dgvMovies.CurrentRow == null) return;
        int id = Convert.ToInt32(_dgvMovies.CurrentRow.Cells["Id"].Value ?? 0);
        RunSafely(() =>
        {
            _movieService.Delete(id);
            RefreshAllData();
            MessageBox.Show("Film silindi!", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void BtnAddSession_Click(object? sender, EventArgs e)
    {
        if (_cmbSessionMovie.SelectedValue == null) return;
        RunSafely(() =>
        {
            _sessionService.Add(new SessionDto
            {
                MovieId = Convert.ToInt32(_cmbSessionMovie.SelectedValue ?? 0),
                Hall = Convert.ToInt32(_cmbSessionHall.SelectedItem ?? 1),
                StartTime = _dtpSessionStart.Value,
                Price = _numSessionPrice.Value
            });
            RefreshAllData();
            MessageBox.Show("Seans uğurla yaradıldı!", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void BtnDeleteSession_Click(object? sender, EventArgs e)
    {
        if (_dgvSessions.CurrentRow == null) return;
        int id = Convert.ToInt32(_dgvSessions.CurrentRow.Cells["Id"].Value ?? 0);
        RunSafely(() =>
        {
            _sessionService.Delete(id);
            RefreshAllData();
            MessageBox.Show("Seans silindi!", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void BtnSellTicket_Click(object? sender, EventArgs e)
    {
        if (_cmbTicketSession.SelectedItem is not SessionComboItem item) return;
        if (_selectedRow == 0 || _selectedSeat == 0)
        {
            MessageBox.Show("Əvvəlcə xəritədən yaşıl (boş) oturacaq seçin!", "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        RunSafely(() =>
        {
            var ticket = _ticketService.SellTicket(item.Session.Id, _selectedRow, _selectedSeat, _txtCustomerName.Text, (int)_numCustomerAge.Value);
            _txtCustomerName.Clear();
            _selectedRow = 0;
            _selectedSeat = 0;
            _lblSelectedSeat.Text = "💺 Oturacaq: Xəritədən yaşıl yerə klikləyin";
            RefreshAllData();
            MessageBox.Show($"Bilet satıldı: #{ticket.Id}\n{ticket.MovieTitle} | Zal {ticket.Hall}\nSıra {ticket.Row}, Yer {ticket.Seat} | {ticket.Price:0.00} AZN",
                "Qəbz", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void BtnRefundTicket_Click(object? sender, EventArgs e)
    {
        if (_dgvTickets.CurrentRow == null) return;
        int ticketId = Convert.ToInt32(_dgvTickets.CurrentRow.Cells["Id"].Value ?? 0);

        if (MessageBox.Show($"#{ticketId} nömrəli bilet qaytarılsın?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        RunSafely(() =>
        {
            var refunded = _ticketService.RefundTicket(ticketId);
            RefreshAllData();
            MessageBox.Show($"Bilet qaytarıldı. Sıra {refunded.Row}, yer {refunded.Seat} yenidən boşdur.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void RefreshAllData()
    {
        var movies = _movieService.GetAll();
        var sessions = _sessionService.GetAll();
        var revenues = _reportService.GetRevenueByMovie();

        _lblTopStats.Text = $"🎞 {movies.Count} Film   |   🕒 {sessions.Count} Seans   |   💰 {revenues.Sum(r => r.TotalRevenue):0.00} AZN";

        LoadMovies(_txtSearchMovie?.Text ?? "");
        LoadSessions();
        LoadTicketSessionsCombo();
        LoadReports();
    }

    private void LoadMovies(string query)
    {
        _dgvMovies.DataSource = _movieService.SearchByTitle(query)
            .Select(m => new { m.Id, Ad = m.Title, Janr = m.Genre, Müddət = $"{m.DurationMinutes} dəq", Yaş = $"{m.AgeLimit}+" })
            .ToList();

        _cmbSessionMovie.DataSource = _movieService.GetAll();
    }

    private void LoadSessions()
    {
        var source = _chkOnlyToday.Checked ? _sessionService.GetTodaySessions() : _sessionService.GetAll();
        _dgvSessions.DataSource = source
            .Select(s => new
            {
                s.Id,
                Film = s.MovieTitle,
                Zal = $"Zal {s.Hall}",
                Vaxt = $"{s.StartTime:dd.MM.yyyy HH:mm}–{s.EndTime:HH:mm}",
                Qiymət = $"{s.Price:0.00} AZN",
                Yer = $"{s.SoldCount}/40"
            }).ToList();
    }

    private void LoadTicketSessionsCombo()
    {
        int? prevId = (_cmbTicketSession.SelectedItem as SessionComboItem)?.Session.Id;
        var items = _sessionService.GetAll().Select(s => new SessionComboItem(s)).ToList();
        _cmbTicketSession.DataSource = items;

        if (prevId.HasValue)
        {
            var match = items.FirstOrDefault(i => i.Session.Id == prevId.Value);
            if (match != null) _cmbTicketSession.SelectedItem = match;
        }
        RefreshSeatMapAndTickets();
    }

    private void RefreshSeatMapAndTickets()
    {
        var t = CurrentTheme;
        _pnlSeats.Controls.Clear();
        if (_cmbTicketSession.SelectedItem is not SessionComboItem item)
        {
            _lblSessionInfo.Text = "";
            _dgvTickets.DataSource = null;
            return;
        }

        var session = item.Session;
        var movie = _movieService.GetById(session.MovieId);
        var soldSeats = _ticketService.GetSoldSeats(session.Id);

        _lblSessionInfo.Text = $"Zal {session.Hall}  •  {session.Price:0.00} AZN  •  {movie?.AgeLimit ?? 0}+  •  Boş yer: {40 - soldSeats.Count}/40";

        for (int r = 1; r <= 5; r++)
        {
            _pnlSeats.Controls.Add(new Label
            {
                Text = $"Sıra {r}",
                Left = 0,
                Top = (r - 1) * 47 + 11,
                Width = 52,
                ForeColor = t.TextSub,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            });

            for (int s = 1; s <= 8; s++)
            {
                int row = r, seat = s;
                bool isSold = soldSeats.Contains((row, seat));
                bool isSelected = (_selectedRow == row && _selectedSeat == seat);

                var btn = new Button
                {
                    Text = isSold ? "✕" : $"{seat}",
                    Left = 56 + (s - 1) * 46,
                    Top = (r - 1) * 47 + 3,
                    Width = 41,
                    Height = 39,
                    Enabled = !isSold,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = isSold ? t.Red : (isSelected ? t.Primary : t.Green),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Cursor = isSold ? Cursors.No : Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                MakeRounded(btn, 8);

                btn.Click += (sender, args) =>
                {
                    _selectedRow = row;
                    _selectedSeat = seat;
                    _lblSelectedSeat.Text = $"💺 Seçilmiş oturacaq: Sıra {row}, Yer {seat}";
                    RefreshSeatMapAndTickets();
                };

                _pnlSeats.Controls.Add(btn);
            }
        }

        _dgvTickets.DataSource = _ticketService.GetBySessionId(session.Id)
            .Select(tk => new { tk.Id, Sıra = tk.Row, Yer = tk.Seat, Müştəri = tk.CustomerName, Qiymət = $"{tk.Price:0.00} AZN" })
            .ToList();
    }

    private void LoadReports()
    {
        var revenues = _reportService.GetRevenueByMovie();
        _dgvRevenue.DataSource = revenues
            .Select(r => new { Film = r.MovieTitle, Bilet = r.TicketsSold, Gəlir = $"{r.TotalRevenue:0.00} AZN" })
            .ToList();

        _lblTotalRevenue.Text = $"💰 Ümumi Gəlir: {revenues.Sum(r => r.TotalRevenue):0.00} AZN";
        _lblTotalTickets.Text = $"🎟 Satılmış Bilet: {revenues.Sum(r => r.TicketsSold)} ədəd";

        _dgvOccupancy.DataSource = _sessionService.GetAll()
            .Select(s => new
            {
                Film = s.MovieTitle,
                Vaxt = s.StartTime.ToString("dd.MM HH:mm"),
                Zal = $"Zal {s.Hall}",
                Yer = $"{s.SoldCount}/40",
                Doluluq = $"{Math.Round(s.SoldCount * 100.0 / 40)}%"
            }).ToList();
    }

    private static void PaintGradient(Graphics g, Rectangle rect, Color c1, Color c2, float angle)
    {
        if (rect.Width <= 0 || rect.Height <= 0) return;
        using var brush = new LinearGradientBrush(rect, c1, c2, angle);
        g.FillRectangle(brush, rect);
    }

    private DataGridView CreateThemedGrid()
    {
        var t = CurrentTheme;
        var dgv = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = t.CardBg,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = t.InputBg,
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false,
            RowTemplate = { Height = 34 }
        };

        dgv.ColumnHeadersDefaultCellStyle.BackColor = t.SidebarBg;
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = t.Gold;
        dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        dgv.ColumnHeadersHeight = 38;

        dgv.DefaultCellStyle.BackColor = t.CardBg;
        dgv.DefaultCellStyle.ForeColor = t.TextMain;
        dgv.DefaultCellStyle.SelectionBackColor = t.Primary;
        dgv.DefaultCellStyle.SelectionForeColor = Color.White;
        dgv.AlternatingRowsDefaultCellStyle.BackColor = t.InputBg;

        return dgv;
    }

    private static Button CreateStyledButton(string text, int left, int top, int width, int height, Color bg)
    {
        var btn = new Button
        {
            Text = text,
            Left = left,
            Top = top,
            Width = width,
            Height = height,
            BackColor = bg,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        MakeRounded(btn, 8);
        return btn;
    }

    private TextBox CreateStyledTextBox(int left, int top, int width) => new()
    {
        Left = left,
        Top = top,
        Width = width,
        BackColor = CurrentTheme.InputBg,
        ForeColor = CurrentTheme.TextMain,
        BorderStyle = BorderStyle.FixedSingle
    };

    private NumericUpDown CreateStyledNumeric(int left, int top, int width, decimal min, decimal max, decimal val) => new()
    {
        Left = left,
        Top = top,
        Width = width,
        Minimum = min,
        Maximum = max,
        Value = val,
        BackColor = CurrentTheme.InputBg,
        ForeColor = CurrentTheme.TextMain
    };

    private ComboBox CreateStyledCombo(int left, int top, int width) => new()
    {
        Left = left,
        Top = top,
        Width = width,
        DropDownStyle = ComboBoxStyle.DropDownList,
        BackColor = CurrentTheme.InputBg,
        ForeColor = CurrentTheme.TextMain,
        FlatStyle = FlatStyle.Flat
    };

    private Label CreateFieldLabel(string text, int top) => new()
    {
        Text = text,
        Top = top,
        Left = 16,
        Width = 145,
        ForeColor = CurrentTheme.TextSub,
        Font = new Font("Segoe UI", 9.5F)
    };

    private Panel CreateLegendBadge(string text, Color color, int left)
    {
        var p = new Panel { Left = left, Top = 2, Width = 120, Height = 22 };
        var box = new Panel { Left = 0, Top = 3, Width = 16, Height = 16, BackColor = color };
        MakeRounded(box, 4);
        var lbl = new Label { Text = text, Left = 22, Top = 1, Width = 95, ForeColor = CurrentTheme.TextSub, Font = new Font("Segoe UI", 9F) };
        p.Controls.Add(box);
        p.Controls.Add(lbl);
        return p;
    }

    private static void MakeRounded(Control ctrl, int radius)
    {
        var path = new GraphicsPath();
        path.AddArc(0, 0, radius, radius, 180, 90);
        path.AddArc(ctrl.Width - radius, 0, radius, radius, 270, 90);
        path.AddArc(ctrl.Width - radius, ctrl.Height - radius, radius, radius, 0, 90);
        path.AddArc(0, ctrl.Height - radius, radius, radius, 90, 90);
        path.CloseFigure();
        ctrl.Region = new Region(path);
    }

    private static void RunSafely(Action action)
    {
        try { action(); }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Biznes Qaydası Xətası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private sealed class SessionComboItem(SessionDto session)
    {
        public SessionDto Session { get; } = session;
        public override string ToString() => $"#{Session.Id} | {Session.MovieTitle} ({Session.StartTime:dd.MM HH:mm} - Zal {Session.Hall})";
    }
}
