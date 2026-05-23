using Microsoft.VisualBasic;
using Newtonsoft.Json;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using static sample.Form1;

namespace sample
{
    public partial class Form1 : Form
    {
        Conversation currentConversation = null;
        List<ChatMessage> history = new List<ChatMessage>();
        List<Conversation> conversations = new List<Conversation>();

        public Form1()
        {
            InitializeComponent();
        }

        public class Conversation
        {
            public string Title { get; set; }
            public List<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
        }

        public class ChatMessage
        {
            public string Role { get; set; }
            public string Text { get; set; }
        }

        void AddMessage(string role, string text)
        {
            Panel bubble = new Panel();
            bubble.AutoSize = true;
            bubble.Padding = new Padding(10);
            bubble.Margin = new Padding(8);

            Label lbl = new Label();
            lbl.Text = text;
            lbl.AutoSize = true;
            lbl.MaximumSize = new Size(400, 0);

            bubble.Controls.Add(lbl);

            if (role == "user")
                bubble.BackColor = Color.LightBlue;
            else
                bubble.BackColor = Color.LightGray;

            flpChat.Controls.Add(bubble);
            flpChat.ScrollControlIntoView(bubble);
        }

        private async void btnask_Click(object sender, EventArgs e)
        {
            string apiKey = "AIzaSyAot5wUanjaTp4G8A_EWDmBAvBdmdzbfeI";
            string prompt = txtprompt.Text;

            if (string.IsNullOrWhiteSpace(prompt))
                return;

            if (currentConversation == null)
            {
                string dynamicTitle = prompt.Length > 20 ? prompt.Substring(0, 20) + "..." : prompt;

                currentConversation = new Conversation
                {
                    Title = dynamicTitle
                };

                conversations.Add(currentConversation);

                lstChats.Items.Add(currentConversation.Title);

                lstChats.SelectedIndex = lstChats.Items.Count - 1;
            }

            AddChatBubble(prompt, true);

            currentConversation.Messages.Add(new ChatMessage
            {
                Role = "user",
                Text = prompt
            });

            txtprompt.Clear();
            lblloading.Visible = true;

            try
            {
                string output = await CallGemini(prompt);
                AddChatBubble(output, false);

                currentConversation.Messages.Add(new ChatMessage
                {
                    Role = "ai",
                    Text = output
                });
            }
            catch (Exception ex)
            {
                AddChatBubble("Error: " + ex.Message, false);
            }

            lblloading.Visible = false;
        }

        public async Task<string> CallGemini(string prompt)
        {
            using (HttpClient client = new HttpClient())
            {
                string apiKey = "AIzaSyAot5wUanjaTp4G8A_EWDmBAvBdmdzbfeI";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    }
                };

                string json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                string url =
                    $"https://generativelanguage.googleapis.com/v1beta/models/gemini-flash-latest:generateContent?key={apiKey}";

                HttpResponseMessage response = await client.PostAsync(url, content);
                string responseString = await response.Content.ReadAsStringAsync();

                dynamic result = JsonConvert.DeserializeObject(responseString);

                return result.candidates[0].content.parts[0].text;
            }
        }

        private void flpChat_Paint(object sender, PaintEventArgs e)
        {



        }

        private void lblloading_Click(object sender, EventArgs e)
        {

        }

        private void txtprompt_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblloading.Visible = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnNewChat_Click(object sender, EventArgs e)
        {
            currentConversation = null;

            lstChats.SelectedIndex = -1;

            flpChat.Controls.Clear();

            txtprompt.Clear();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lstChats_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstChats.SelectedIndex < 0) return;

            currentConversation = conversations[lstChats.SelectedIndex];

            flpChat.Controls.Clear();

            foreach (var msg in currentConversation.Messages)
            {
                AddMessage(msg.Role, msg.Text);
            }
        }

        private void lstChats_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            ListBox list = (ListBox)sender;
            string itemText = list.Items[e.Index].ToString();

            Color backColor = (e.State & DrawItemState.Selected) == DrawItemState.Selected
                ? Color.FromArgb(45, 85, 155)  
                : list.BackColor;              

            Color textColor = (e.State & DrawItemState.Selected) == DrawItemState.Selected
                ? Color.White
                : Color.FromArgb(220, 220, 220); 

            using (SolidBrush backBrush = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(backBrush, e.Bounds);
            }

            int leftPadding = 12;
            Rectangle textBounds = new Rectangle(
                e.Bounds.X + leftPadding,
                e.Bounds.Y,
                e.Bounds.Width - leftPadding,
                e.Bounds.Height
            );

            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
            TextRenderer.DrawText(e.Graphics, itemText, list.Font, textBounds, textColor, flags);

            e.DrawFocusRectangle();
        }

        private void AddChatBubble(string text, bool isUser)
        {
            Panel bubblePanel = new Panel();
            bubblePanel.Width = flpChat.DisplayRectangle.Width - 45;
            bubblePanel.Height = 0;
            bubblePanel.AutoSize = true;

            int maxBubbleWidth = (int)(flpChat.Width * 0.75);

            Label lblMessage = new Label();
            lblMessage.Text = text;
            lblMessage.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblMessage.Padding = new Padding(12);

            if (isUser)
            {
                lblMessage.AutoSize = true;
                lblMessage.MaximumSize = new Size(maxBubbleWidth, 0);
                lblMessage.BackColor = Color.FromArgb(100, 149, 237); 
                lblMessage.ForeColor = Color.White;

                bubblePanel.Controls.Add(lblMessage);
                lblMessage.Refresh();

                lblMessage.Left = bubblePanel.Width - lblMessage.Width - 10;
                lblMessage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }
            else
            {
                lblMessage.BackColor = Color.FromArgb(240, 240, 240); 
                lblMessage.ForeColor = Color.FromArgb(30, 30, 30);
                lblMessage.Left = 10;
                lblMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left;

                lblMessage.AutoSize = false;
                lblMessage.Width = maxBubbleWidth;

                using (Graphics g = lblMessage.CreateGraphics())
                {
                    SizeF size = g.MeasureString(text, lblMessage.Font, maxBubbleWidth - 24);

                    lblMessage.Height = (int)Math.Ceiling(size.Height) + 35;
                }

                bubblePanel.Controls.Add(lblMessage);
            }

            flpChat.Controls.Add(bubblePanel);

            flpChat.ScrollControlIntoView(bubblePanel);
        }
    }
}

