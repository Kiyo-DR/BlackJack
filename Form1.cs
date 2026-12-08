using System.Drawing;
using System.Drawing.Drawing2D;
using System.Security.Cryptography;

namespace BlackJack
{
    public partial class Form1 : Form
    {
        private sealed record Card(int Value, int Shape);

        private enum GamePhase { Betting, Playing, GameOver }
        private enum RoundOutcome { Blackjack, Win, Loss, Draw }

        private const decimal StartingMoney = 500m; // Pinigu pradžia
        private const decimal SmallestChip = 5m;

        // Žaidėjo ir dalintojo kortos rankoje
        private readonly List<Card> playerCards = [];
        private readonly List<Card> dealerCards = [];
        private int sum;       
        private int dealerSum;    
        private int playerAces;   
        private int dealerAces;   
        private bool revealDealer; 

        private decimal balance;    
        private decimal currentBet; 
        private GamePhase phase;    

        // Kortos
        private static readonly string[] Shapes = ["clubs", "spades", "hearts", "diamonds"];
        // [KORTŲ PAVEIKSLĖLIAI] Įkelti kortų paveikslėliai, kad nereikėtų jų krauti kiekvieną kartą
        private static readonly Dictionary<string, Image?> CardImageCache = [];

        // žetonai
        // [ŽETONŲ PAVEIKSLĖLIAI] Žetonų paveikslėliai: įprasti ir pilki (kai žetonas neaktyvus)
        private readonly Dictionary<Button, Image> chipImages = [];
        private readonly Dictionary<Button, Image> chipImagesDisabled = [];

        private Button[] ChipButtons => [buttonChip5, buttonChip10, buttonChip20, buttonChip50, buttonChip100];

        public Form1()
        {
            InitializeComponent();
            MakeChipsRound();
            balance = StartingMoney;
            EnterBettingPhase("Place your bet with the chips, then click Deal.");
        }

        // ---------- Pinigai ir statymai ----------

        // Paverčia sumą tekstu
        private static string FormatMoney(decimal amount) => $"${amount:0.##}";

        private void MakeChipsRound()
        {
            foreach (Button chip in ChipButtons)
            {
                chip.FlatAppearance.BorderSize = 0;
                using var path = new GraphicsPath();
                path.AddEllipse(0, 0, chip.Width, chip.Height);
                chip.Region = new Region(path);

                // [ŽETONŲ PAVEIKSLĖLIAI] Kiekvienam žetonui uždedamas paveikslėlis chip5.png, chip10.png ...
                chip.BackgroundImageLayout = ImageLayout.Zoom;
                chip.FlatAppearance.MouseOverBackColor = chip.BackColor;
                chip.FlatAppearance.MouseDownBackColor = chip.BackColor;
                if (chip.Tag is string tag && LoadImage($"chip{tag}.png") is Image image)
                {
                    chipImages[chip] = image;
                    chipImagesDisabled[chip] = ToolStripRenderer.CreateDisabledImage(image);
                    chip.BackgroundImage = image;
                    chip.Text = "";
                }
            }
        }

        // [ŽETONŲ IR KORTŲ PAVEIKSLĖLIAI]
        private static Image? LoadImage(string name)
        {
            using Stream? stream = typeof(Form1).Assembly.GetManifestResourceStream(name);
            if (stream == null)
                return null;
            using Image temp = Image.FromStream(stream);
            return new Bitmap(temp);
        }

        // Statymo phase
        private void EnterBettingPhase(string message)
        {
            phase = GamePhase.Betting;
            labelStatus.Text = message;
            UpdateMoneyDisplay();
        }



        private void Chip_Click(object? sender, EventArgs e)
        {
            if (phase != GamePhase.Betting)
                return;
            // Paimamas žetono Tag ir paverčiamas skaičiumi
            if (sender is not Button { Tag: string tag } || !int.TryParse(tag, out int amount))
                return;
            if (balance < amount)
                return;

            // Pinigai perkeliami iš balanso į statymą
            balance -= amount;
            currentBet += amount;
            labelStatus.Text = $"Bet: {FormatMoney(currentBet)}. Add more chips or click Deal.";
            UpdateMoneyDisplay();
        }

        // "Clear Bet"
        private void buttonClearBet_Click(object? sender, EventArgs e)
        {
            if (phase != GamePhase.Betting || currentBet == 0)
                return;

            balance += currentBet;
            currentBet = 0;
            labelStatus.Text = "Bet cleared. Place your bet with the chips, then click Deal.";
            UpdateMoneyDisplay();
        }

        // "Restart"
        private void RestartGame()
        {
            balance = StartingMoney;
            currentBet = 0;
            playerCards.Clear();
            dealerCards.Clear();
            sum = 0;
            dealerSum = 0;
            revealDealer = false;
            RefreshHands();
            EnterBettingPhase($"New game! You have {FormatMoney(balance)}. Place your bet.");
        }

        //
        private void UpdateMoneyDisplay()
        {
            labelBalance.Text = FormatMoney(balance);
            labelBet.Text = $"Bet: {FormatMoney(currentBet)}";

            bool betting = phase == GamePhase.Betting;
            foreach (Button chip in ChipButtons)
            {
                chip.Enabled = betting && chip.Tag is string tag && int.TryParse(tag, out int value) && balance >= value;
                // [ŽETONŲ PAVEIKSLĖLIAI] Neaktyvus žetonas rodomas pilkas
                if (chipImages.TryGetValue(chip, out Image? image))
                    chip.BackgroundImage = chip.Enabled ? image : chipImagesDisabled[chip];
            }
            buttonClearBet.Enabled = betting && currentBet > 0;

            // Button 1 phases
            switch (phase)
            {
                case GamePhase.Betting:
                    button1.Text = "Deal";
                    button1.Enabled = currentBet > 0;
                    break;
                case GamePhase.Playing:
                    button1.Text = "Hit";
                    button1.Enabled = true;
                    break;
                case GamePhase.GameOver:
                    button1.Text = "Restart";
                    button1.Enabled = true;
                    break;
            }
            button2.Enabled = phase == GamePhase.Playing;
        }

        // ---------- Kortos ----------

        private static Card GenerateCard()
        {
            int card = RandomNumberGenerator.GetInt32(1, 14);
            int shape = RandomNumberGenerator.GetInt32(0, 4);
            return new Card(card, shape);
        }

        // [KORTŲ PAVEIKSLĖLIAI] Randa kortos paveikslėlį
        private static Image? GetCardImage(Card card) => GetCachedImage($"{Shapes[card.Shape]}{card.Value}.png");

        // [KORTŲ PAVEIKSLĖLIAI] Kortos nugarėlė
        private static Image? GetCardBackImage() => GetCachedImage("back.png");

        private static Image? GetCachedImage(string name)
        {
            if (!CardImageCache.TryGetValue(name, out Image? image))
            {
                image = LoadImage(name);
                CardImageCache[name] = image;
            }
            return image;
        }

        private static int CardPoints(Card card) => Math.Min(card.Value, 10);

        private static int AddCardValue(int total, int card, ref int aces)
        {
            if (card == 1)
            {
                aces++;
                total += 11;
            }
            else
            {
                total += card;
            }

            while (total > 21 && aces > 0)
            {
                total -= 10;
                aces--;
            }

            return total;
        }

        // Pradeda naują raundą
        private void StartNewRound()
        {
            playerCards.Clear();
            dealerCards.Clear();
            sum = 0;
            dealerSum = 0;
            playerAces = 0;
            dealerAces = 0;
            revealDealer = false;
            phase = GamePhase.Playing;

            // Dalinama žaidmo eilėmis tarp žaidėtojo ...
            for (int card = 0; card < 2; card++)
            {
                AddPlayerCard(GenerateCard());
                AddDealerCard(GenerateCard());
            }

            labelStatus.Text = $"Bet: {FormatMoney(currentBet)}. Choose Hit or Stand.";
            UpdateMoneyDisplay();
            RefreshHands();

            // 21 BLACKJACK
            bool playerBlackjack = sum == 21;
            bool dealerBlackjack = dealerSum == 21;
            if (playerBlackjack || dealerBlackjack)
            {
                if (playerBlackjack && dealerBlackjack)
                    FinishRound("Both have 21. Push!", RoundOutcome.Draw);
                else if (playerBlackjack)
                    FinishRound("Blackjack!", RoundOutcome.Blackjack);
                else
                    FinishRound("Dealer has blackjack. You lose.", RoundOutcome.Loss);
            }
        }

        // Prideda kortą žaidėjui ir perskaičiuoja jo sumą
        private void AddPlayerCard(Card card)
        {
            playerCards.Add(card);
            sum = AddCardValue(sum, CardPoints(card), ref playerAces);
        }

        // Prideda kortą dalintojui ir perskaičiuoja jo sumą
        private void AddDealerCard(Card card)
        {
            dealerCards.Add(card);
            dealerSum = AddCardValue(dealerSum, CardPoints(card), ref dealerAces);
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            switch (phase)
            {
                case GamePhase.Betting:
                    if (currentBet > 0)
                        StartNewRound();
                    return;
                case GamePhase.GameOver:
                    RestartGame();
                    return;
            }

            // "Hit"
            AddPlayerCard(GenerateCard());
            if (sum > 21)
            {
                FinishRound("You bust. You lose.", RoundOutcome.Loss);
                return;
            }

            labelStatus.Text = $"Your total is {sum}. Hit again or Stand.";
            RefreshHands();
        }

        // "Stand"
        private void button2_Click(object? sender, EventArgs e)
        {
            if (phase != GamePhase.Playing)
                return;

            // Dalintojas ima kortas
            while (dealerSum <= 17)
                AddDealerCard(GenerateCard());

            // Nustatoma kas laimėjo
            RoundOutcome outcome = dealerSum > 21 || sum > dealerSum
                ? RoundOutcome.Win
                : sum < dealerSum
                    ? RoundOutcome.Loss
                    : RoundOutcome.Draw;

            string result = outcome switch
            {
                RoundOutcome.Win when dealerSum > 21 => "Dealer busts! You win!",
                RoundOutcome.Win => "You win!",
                RoundOutcome.Loss => "Dealer wins!",
                _ => "Draw."
            };

            FinishRound(result, outcome);
        }

        // Užbaigia raundą: atskleidžia dalintojo kortą, išmoka pinigus
        private void FinishRound(string result, RoundOutcome outcome)
        {
            if (phase != GamePhase.Playing)
                return;

            revealDealer = true;

            string moneyText;
            switch (outcome)
            {
                case RoundOutcome.Blackjack:
                    decimal blackjackWin = currentBet * 1.5m; // moka 3:2
                    balance += currentBet + blackjackWin;
                    moneyText = $"You won {FormatMoney(blackjackWin)}!";
                    break;
                case RoundOutcome.Win:
                    balance += currentBet * 2; // grąžinamas statymas
                    moneyText = $"You won {FormatMoney(currentBet)}!";
                    break;
                case RoundOutcome.Draw:
                    balance += currentBet; // lygiosios
                    moneyText = "Your bet is returned.";
                    break;
                default: // pralaimėta
                    moneyText = $"You lost {FormatMoney(currentBet)}.";
                    break;
            }
            currentBet = 0;
            RefreshHands();

            if (balance < SmallestChip)
            {
                phase = GamePhase.GameOver;
                labelStatus.Text = $"{result} {moneyText} You're out of money!";
                UpdateMoneyDisplay();

                MessageBox.Show(this,
                    $"{result} {moneyText}\n\nYou're out of money! The game is over.\nPress OK to restart.",
                    "Game over",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                RestartGame();
            }
            else
            {
                EnterBettingPhase($"{result} {moneyText} Place your next bet.");
            }
        }

        private void RefreshHands()
        {
            RenderHand(pictureBox1, playerCards, false);
            RenderHand(pictureBox2, dealerCards, !revealDealer);
            labelPlayerScore.Text = playerCards.Count > 0
                ? $"Player total: {sum}"
                : "Player total:";
            labelDealerScore.Text = revealDealer
                ? $":Dealer Total {dealerSum}"
                : ":Dealer Total ?";
        }


        // Jei hideSecondCard = true, antra dalintojo korta rodoma kaip mėlyna su "?"
        private static void RenderHand(PictureBox picture, List<Card> cards, bool hideSecondCard)
        {
            var bitmap = new Bitmap(picture.Width, picture.Height);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(picture.BackColor);
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                // [KORTŲ PAVEIKSLĖLIAI]
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                if (cards.Count > 0)
                {
                    const int margin = 10;
                    const int gap = 10;
                    // [KORTŲ PAVEIKSLĖLIAI]
                    const float cardAspectRatio = 116f / 161f;
                    int usableHeight = picture.ClientSize.Height - margin * 2;
                    int usableWidth = picture.ClientSize.Width - margin * 2 - gap * (cards.Count - 1);
                    int cardWidth = Math.Max(1, Math.Min(
                        (int)(usableHeight * cardAspectRatio),
                        usableWidth / cards.Count));
                    int cardHeight = Math.Max(1, (int)(cardWidth / cardAspectRatio));
                    int totalCardsWidth = cards.Count * cardWidth + (cards.Count - 1) * gap;
                    int firstX = Math.Max(margin, (picture.ClientSize.Width - totalCardsWidth) / 2);
                    int firstY = Math.Max(margin, (picture.ClientSize.Height - cardHeight) / 2);
                    float scale = cardHeight / 130f;

                    using var rankFont = new Font("Segoe UI", Math.Max(8f, 14f * scale), FontStyle.Bold);
                    using var hiddenFont = new Font("Segoe UI", Math.Max(18f, 34f * scale), FontStyle.Bold);
                    using var borderPen = new Pen(Color.Black, 1);

                    for (int index = 0; index < cards.Count; index++)
                    {
                        int x = firstX + index * (cardWidth + gap);
                        var rectangle = new Rectangle(x, firstY, cardWidth, cardHeight);

                        // Paslėpta dalintojo korta
                        if (hideSecondCard && index == 1)
                        {
                            // [KORTŲ PAVEIKSLĖLIAI]
                            Image? backImage = GetCardBackImage();
                            if (backImage != null)
                            {
                                graphics.DrawImage(backImage, rectangle);
                                continue;
                            }

                            graphics.FillRectangle(Brushes.MidnightBlue, rectangle);
                            graphics.DrawRectangle(Pens.White, rectangle);
                            graphics.DrawString("?", hiddenFont, Brushes.White,
                                x + cardWidth * 0.3f, firstY + cardHeight * 0.2f);
                            continue;
                        }

                        // rėmelis
                        Card card = cards[index];
                        // [KORTŲ PAVEIKSLĖLIAI]
                        Image? cardImage = GetCardImage(card);
                        if (cardImage != null)
                        {
                            graphics.DrawImage(cardImage, rectangle);
                            continue;
                        }

                        graphics.FillRectangle(Brushes.WhiteSmoke, rectangle);
                        graphics.DrawRectangle(borderPen, rectangle);
                        Brush brush = card.Shape >= 2 ? Brushes.Firebrick : Brushes.Black;
                        graphics.DrawString($"{card.Value} {Shapes[card.Shape]}", rankFont, brush,
                            x + cardWidth * 0.06f, firstY + cardHeight * 0.03f);
                    }
                }
            }

            // Naujas paveikslėlis įdedamas, o senas ištrinamas iš atminties
            Image? previousImage = picture.Image;
            picture.Image = bitmap;
            previousImage?.Dispose();
        }

        // Uždarant langą atlaisvinami kortų paveikslėliai
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            pictureBox1.Image?.Dispose();
            pictureBox2.Image?.Dispose();
            // [ŽETONŲ PAVEIKSLĖLIAI]
            foreach (Image image in chipImages.Values)
                image.Dispose();
            foreach (Image image in chipImagesDisabled.Values)
                image.Dispose();
            base.OnFormClosed(e);
        }

        private void labelDealerScore_Click(object sender, EventArgs e)
        {

        }

        private void labelTitle_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
