using PaymentTerminal.Helpers;
using PaymentTerminal.Pages;
using PaymentTerminal.Repositories;

namespace PaymentTerminal.Forms;

public partial class MainForm : Form
{
    private User? user;
    private System.Windows.Forms.Timer? clockTimer;
    private Control? activePage;
    private string activeKey = "Home";
    private Color selectedNavBackground, selectedNavForeground, normalNavBackground, normalNavForeground;

    private static readonly (string Code, string Name)[] Categories =
    {
        ("BANK", "Bank xidmətləri"),
        ("MOBILE", "Mobil operatorlar"),
        ("UTILITY", "Kommunal xidmətlər"),
        ("INTERNET", "İnternet və TV"),
        ("GOVERNMENT", "Dövlət ödənişləri"),
        ("OTHER", "Digər xidmətlər")
    };

    // Visual Studio uses this constructor: no database calls or timers.
    public MainForm() => InitializeComponent();

    public MainForm(User user) : this()
    {
        this.user = user;
        selectedNavBackground = navHomePanel.BackColor;
        selectedNavForeground = navHomeButton.ForeColor;
        normalNavBackground = navBANKPanel.BackColor;
        normalNavForeground = navBANKButton.ForeColor;
        welcomeLabel.Text = "Xoş gəlmisiniz, " + user.First;
        accountName.Text = user.First + " " + user.Last;
        homePage.CategorySelected += code => Ui.Safe(() => ShowCategory(code));
        activePage = homePage;
        clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        clockTimer.Tick += (_, _) => UpdateClock();
        Shown += (_, _) => { UpdateClock(); clockTimer.Start(); Ui.Safe(ShowHome); };
        FormClosed += (_, _) => clockTimer.Dispose();
    }

    private void UpdateClock() => clockLabel.Text = DateTime.Now.ToString("dd.MM.yyyy  HH:mm:ss");
    private User CurrentUser => user ?? throw new InvalidOperationException("İstifadəçi daxil olmayıb.");

    private void DisplayPage(Control page, string key)
    {
        contentHost.SuspendLayout();
        if (activePage != null && activePage != page && activePage != homePage)
        {
            contentHost.Controls.Remove(activePage);
            activePage.Dispose();
        }
        homePage.Visible = page == homePage;
        if (page != homePage)
        {
            page.Dock = DockStyle.Fill;
            contentHost.Controls.Add(page);
            page.BringToFront();
        }
        else homePage.BringToFront();
        activePage = page;
        contentHost.ResumeLayout(true);
        SetNavigation(key);
    }

    private void SetNavigation(string key)
    {
        if (activeKey == key) return;
        activeKey = key;
        var entries = new (string Key, Panel Panel, Label Icon, Button Button)[]
        {
            ("Home", navHomePanel, navHomeIcon, navHomeButton),
            ("BANK", navBANKPanel, navBANKIcon, navBANKButton),
            ("MOBILE", navMOBILEPanel, navMOBILEIcon, navMOBILEButton),
            ("UTILITY", navUTILITYPanel, navUTILITYIcon, navUTILITYButton),
            ("INTERNET", navINTERNETPanel, navINTERNETIcon, navINTERNETButton),
            ("GOVERNMENT", navGOVERNMENTPanel, navGOVERNMENTIcon, navGOVERNMENTButton),
            ("OTHER", navOTHERPanel, navOTHERIcon, navOTHERButton),
            ("History", navHistoryPanel, navHistoryIcon, navHistoryButton),
            ("Cards", navCardsPanel, navCardsIcon, navCardsButton),
            ("Profile", navProfilePanel, navProfileIcon, navProfileButton)
        };
        foreach (var item in entries)
        {
            bool selected = item.Key == key;
            Color background = selected ? selectedNavBackground : normalNavBackground;
            Color foreground = selected ? selectedNavForeground : normalNavForeground;
            item.Panel.BackColor = item.Icon.BackColor = item.Button.BackColor = background;
            item.Icon.ForeColor = item.Button.ForeColor = foreground;
        }
    }

    private void ShowHome()
    {
        var cards = TerminalRepository.Cards(CurrentUser);
        var history = TerminalRepository.History(CurrentUser);
        int today = history.Rows.Cast<System.Data.DataRow>().Count(row =>
            Convert.ToDateTime(row["Tarix"]).ToLocalTime().Date == DateTime.Today);
        homePage.Bind(cards.Sum(card => card.Balance), today);
        DisplayPage(homePage, "Home");
    }

    private void ShowCategory(string code)
    {
        var services = TerminalRepository.Services(code);
        var page = new CategoryPage();
        page.Bind(Categories.First(category => category.Code == code).Name, code, services, homePage.CategoryStyle(code));
        page.ServiceSelected += service => Ui.Safe(() => ShowPayment(service));
        page.BalanceSelected += () => Ui.Safe(ShowCards);
        DisplayPage(page, code);
    }

    private void ShowCards()
    {
        var cards = TerminalRepository.Cards(CurrentUser);
        var page = new CardsPage();
        page.Bind(cards);
        page.AddRequested += () => Ui.Safe(() =>
        {
            using var form = new AddCardForm(CurrentUser);
            if (form.ShowDialog(this) == DialogResult.OK) ShowCards();
        });
        page.ToggleRequested += card => Ui.Safe(() =>
        {
            TerminalRepository.Toggle(CurrentUser, card);
            ShowCards();
        });
        DisplayPage(page, "Cards");
    }

    private void ShowHistory()
    {
        var table = TerminalRepository.History(CurrentUser);
        var page = new HistoryPage();
        page.Bind(table);
        DisplayPage(page, "History");
    }

    private void ShowProfile()
    {
        var page = new ProfilePage();
        page.Bind(CurrentUser);
        page.CardsRequested += () => Ui.Safe(ShowCards);
        page.HistoryRequested += () => Ui.Safe(ShowHistory);
        DisplayPage(page, "Profile");
    }

    private void ShowPayment(Service service)
    {
        using var form = new PaymentForm(CurrentUser, service);
        if (form.ShowDialog(this) != DialogResult.OK || form.Receipt is not { } receipt) return;
        using var receiptForm = new ReceiptForm(receipt);
        receiptForm.ShowDialog(this);
        ShowHome();
    }

    private void NavHome_Click(object? sender, EventArgs e) => Ui.Safe(ShowHome);
    private void NavBANK_Click(object? sender, EventArgs e) => Ui.Safe(() => ShowCategory("BANK"));
    private void NavMOBILE_Click(object? sender, EventArgs e) => Ui.Safe(() => ShowCategory("MOBILE"));
    private void NavUTILITY_Click(object? sender, EventArgs e) => Ui.Safe(() => ShowCategory("UTILITY"));
    private void NavINTERNET_Click(object? sender, EventArgs e) => Ui.Safe(() => ShowCategory("INTERNET"));
    private void NavGOVERNMENT_Click(object? sender, EventArgs e) => Ui.Safe(() => ShowCategory("GOVERNMENT"));
    private void NavOTHER_Click(object? sender, EventArgs e) => Ui.Safe(() => ShowCategory("OTHER"));
    private void NavHistory_Click(object? sender, EventArgs e) => Ui.Safe(ShowHistory);
    private void NavCards_Click(object? sender, EventArgs e) => Ui.Safe(ShowCards);
    private void NavProfile_Click(object? sender, EventArgs e) => Ui.Safe(ShowProfile);
    private void Logout_Click(object? sender, EventArgs e) => Close();
}
