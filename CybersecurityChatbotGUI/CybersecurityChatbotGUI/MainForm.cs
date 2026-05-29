using System.Drawing;
using System.Windows.Forms;

namespace CybersecurityChatbotGUI
{
    public partial class MainForm : Form
    {
        private ResponseEngine engine = new ResponseEngine();
        private string userName = string.Empty;
        private bool nameEntered = false;

        private System.Windows.Forms.Timer typeTimer = new System.Windows.Forms.Timer();
        private string pendingMessage = string.Empty;
        private int typeIndex = 0;
        private bool isBotMessage = true;
        private Queue<(string text, bool isBot)> messageQueue = new Queue<(string, bool)>();
        private bool isTyping = false;

        public MainForm()
        {
            InitializeComponent();
            typeTimer.Interval = 20;
            typeTimer.Tick += TypeTick;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            VoiceGreeting.PlayGreeting();
            AppendBotMessage("Hello! I'm CyberBot, your Cybersecurity Awareness Assistant.");
            AppendBotMessage("Before we begin, what's your name?");
        }

        private void EnqueueMessage(string text, bool isBot)
        {
            messageQueue.Enqueue((text, isBot));
            if (!isTyping) ProcessNextMessage();
        }

        private void ProcessNextMessage()
        {
            if (messageQueue.Count == 0) { isTyping = false; return; }
            isTyping = true;
            var (text, isBot) = messageQueue.Dequeue();
            pendingMessage = text;
            typeIndex = 0;
            isBotMessage = isBot;

            chatBox.SelectionStart = chatBox.TextLength;
            chatBox.SelectionLength = 0;
            chatBox.SelectionColor = isBot ? Color.Cyan : Color.LimeGreen;
            chatBox.AppendText(isBot ? "\n  BOT: " : "\n  YOU: ");
            chatBox.SelectionColor = Color.White;

            typeTimer.Start();
        }

        private void TypeTick(object sender, EventArgs e)
        {
            if (typeIndex < pendingMessage.Length)
            {
                chatBox.AppendText(pendingMessage[typeIndex].ToString());
                chatBox.ScrollToCaret();
                typeIndex++;
            }
            else
            {
                typeTimer.Stop();
                chatBox.AppendText("\n");
                ProcessNextMessage();
            }
        }

        private void AppendBotMessage(string text) => EnqueueMessage(text, isBot: true);
        private void AppendUserMessage(string text) => EnqueueMessage(text, isBot: false);

        private void SendMessage()
        {
            string input = inputBox.Text.Trim();
            inputBox.Clear();

            if (string.IsNullOrWhiteSpace(input))
            {
                AppendBotMessage("It looks like you didn't type anything. Please enter a question.");
                return;
            }

            AppendUserMessage(input);

            try
            {
                if (!nameEntered)
                {
                    userName = input;
                    nameEntered = true;
                    nameLabel.Text = $"  User: {userName}";
                    AppendBotMessage($"Great to meet you, {userName}! Let's talk about cybersecurity.");
                    AppendBotMessage("Type your question below, or type 'quit' to exit.");
                    return;
                }

                if (input.Equals("quit", StringComparison.OrdinalIgnoreCase) ||
                    input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    AppendBotMessage($"Goodbye, {userName}! Stay safe online. Remember: think before you click!");
                    sendButton.Enabled = false;
                    inputBox.Enabled = false;
                    return;
                }

                string response = engine.GetResponse(input);
                AppendBotMessage(response);

                string interest = engine.GetUserInterest();
                if (!string.IsNullOrEmpty(interest) && new Random().Next(5) == 0)
                    AppendBotMessage($"As someone interested in {interest}, remember to keep reviewing your security habits!");
            }
            catch (Exception ex)
            {
                AppendBotMessage($"Something went wrong: {ex.Message}. Please try again.");
            }
        }

        private void sendButton_Click(object sender, EventArgs e) => SendMessage();

        private void inputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SendMessage();
            }
        }
    }
}