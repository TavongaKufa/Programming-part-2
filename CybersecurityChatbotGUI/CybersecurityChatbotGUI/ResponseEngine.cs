using System;
using System.Collections.Generic;
using System.Linq;

namespace CybersecurityChatbotGUI
{
    public delegate string ResponseHandler(string input);

    class ResponseEngine
    {
        private string lastTopic = string.Empty;
        private Random rng = new Random();
        private UserMemory memory = new UserMemory();

        public ResponseHandler? Handler;

        private Dictionary<string, string> responses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "how are you",         "I'm running smoothly and staying secure! How can I help you today?" },
            { "what's your purpose", "I'm your Cybersecurity Awareness Bot! I help you stay safe online." },
            { "what can i ask",      "You can ask me about: passwords, phishing, scams, privacy, malware, VPNs, firewalls, and more!" },
            { "who are you",         "I'm CyberBot — your personal cybersecurity guide!" },
            { "vpn",                 "A VPN encrypts your internet traffic. Use one when on public Wi-Fi to keep your data private." },
            { "update",              "Always keep your software updated. Updates patch security vulnerabilities that hackers exploit." },
            { "antivirus",           "Antivirus software detects and removes malware. Keep it updated and run regular scans." },
            { "social engineering",  "Social engineering tricks people into revealing confidential info. Be suspicious of unsolicited requests." },
            { "backup",              "Use the 3-2-1 rule: 3 copies of data, on 2 different media types, with 1 stored offsite or in the cloud." },
            { "firewall",            "A firewall monitors incoming and outgoing network traffic. Always keep yours enabled." },
            { "encryption",          "Encryption scrambles your data so only authorised people can read it. Use encrypted apps for sensitive chats." },
            { "ransomware",          "Ransomware locks your files until you pay. Prevent it by keeping backups and never clicking suspicious links." },
        };

        private Dictionary<string, List<string>> multiResponses = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
        {
            { "phishing", new List<string> {
                "Never click links in unsolicited emails — go directly to the website instead.",
                "Phishing emails often create urgency. Take a breath and verify before acting.",
                "Check the sender's actual email address — display names can be faked easily.",
                "Look for spelling mistakes in emails — phishing attempts are often poorly written."
            }},
            { "password", new List<string> {
                "Use a passphrase: 4 random words are easier to remember and harder to crack.",
                "Never reuse passwords. A password manager makes unique passwords effortless.",
                "Enable 2FA alongside strong passwords for a double layer of protection.",
                "Avoid using personal details like birthdays or names in your passwords."
            }},
            { "scam", new List<string> {
                "If something sounds too good to be true online, it probably is a scam.",
                "Never send money to someone you have only met online.",
                "Scammers often pretend to be from banks or government — always verify by calling officially.",
                "Do not share OTP codes with anyone — no legitimate organisation will ask for them."
            }},
            { "privacy", new List<string> {
                "Review the privacy settings on all your social media accounts regularly.",
                "Avoid oversharing personal details online — scammers build profiles from public posts.",
                "Use a private browsing mode and a VPN to reduce tracking online.",
                "Read privacy policies before signing up to new apps or services."
            }},
            { "malware", new List<string> {
                "Malware is harmful software. Never download files from unknown sources.",
                "Keep your operating system updated to close security holes malware exploits.",
                "Be careful with USB drives from unknown sources — they can carry malware.",
                "Use a reputable antivirus and run weekly scans on your device."
            }},
            { "2fa", new List<string> {
                "Two-factor authentication means even a stolen password is not enough to break in.",
                "Use an authenticator app rather than SMS for stronger 2FA protection.",
                "Enable 2FA on your email first — it is the key to all your other accounts."
            }},
            { "two-factor", new List<string> {
                "Two-factor authentication means even a stolen password is not enough to break in.",
                "Use an authenticator app rather than SMS for stronger 2FA protection.",
                "Enable 2FA on your email first — it is the key to all your other accounts."
            }},
            { "browsing", new List<string> {
                "Always check for HTTPS before entering any personal details on a website.",
                "Avoid using public Wi-Fi for banking or shopping — use a VPN instead.",
                "Keep your browser and extensions updated to avoid known vulnerabilities.",
                "Use an ad blocker to reduce exposure to malicious advertisements."
            }}
        };

        private string[] worriedWords = { "worried", "scared", "anxious", "nervous", "afraid" };
        private string[] frustratedWords = { "frustrated", "angry", "annoyed", "confused", "lost", "dont understand", "don't understand" };
        private string[] curiousWords = { "curious", "wondering", "interested", "want to know", "tell me", "explain" };

        private string DetectSentiment(string input)
        {
            if (worriedWords.Any(w => input.Contains(w, StringComparison.OrdinalIgnoreCase))) return "worried";
            if (frustratedWords.Any(w => input.Contains(w, StringComparison.OrdinalIgnoreCase))) return "frustrated";
            if (curiousWords.Any(w => input.Contains(w, StringComparison.OrdinalIgnoreCase))) return "curious";
            return "neutral";
        }

        public string GetResponse(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
                return "I didn't quite understand that. Could you rephrase?";

            if (userInput.Contains("interested in", StringComparison.OrdinalIgnoreCase))
            {
                string[] parts = userInput.ToLower().Split("interested in");
                if (parts.Length > 1)
                {
                    string topic = parts[1].Trim().TrimEnd('.', '!', '?');
                    memory.SetInterest(topic);
                    return $"Great! I'll remember that you're interested in {topic}. It's a crucial part of staying safe online!";
                }
            }

            string[] followUps = { "tell me more", "explain more", "another tip", "more info", "go on", "more", "again", "another" };
            if (followUps.Any(f => userInput.Contains(f, StringComparison.OrdinalIgnoreCase)))
            {
                if (!string.IsNullOrEmpty(lastTopic))
                    return GetTopicResponse(lastTopic);
                else
                    return "I'm not sure what topic to continue on. Could you ask me something specific?";
            }

            string sentiment = DetectSentiment(userInput);
            string prefix = sentiment switch
            {
                "worried" => "It's completely understandable to feel that way. Let me help. ",
                "frustrated" => "I hear you — this can be tricky. Let me clarify. ",
                "curious" => "Great question! Curiosity is the first step to staying safe. ",
                _ => ""
            };

            foreach (var pair in multiResponses)
            {
                if (userInput.Contains(pair.Key, StringComparison.OrdinalIgnoreCase))
                {
                    lastTopic = pair.Key;
                    string tip = pair.Value[rng.Next(pair.Value.Count)];
                    string memoryNote = memory.GetPersonalisedNote(pair.Key);
                    return prefix + tip + memoryNote;
                }
            }

            foreach (var pair in responses)
            {
                if (userInput.Contains(pair.Key, StringComparison.OrdinalIgnoreCase))
                {
                    lastTopic = pair.Key;
                    return prefix + pair.Value;
                }
            }

            return "I'm not sure I understand. Could you try rephrasing? You can ask me about passwords, phishing, scams, privacy, malware, VPNs, and more.";
        }

        private string GetTopicResponse(string topic)
        {
            if (multiResponses.ContainsKey(topic))
            {
                var list = multiResponses[topic];
                return list[rng.Next(list.Count)];
            }
            if (responses.ContainsKey(topic))
                return responses[topic];

            return "I'm not sure what else to add on that topic. Try asking about something else!";
        }

        public string GetUserInterest() => memory.GetInterest();
    }
}