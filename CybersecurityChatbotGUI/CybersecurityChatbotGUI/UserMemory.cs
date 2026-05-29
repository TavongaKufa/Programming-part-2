namespace CybersecurityChatbotGUI
{
    class UserMemory
    {
        private string interest = string.Empty;

        public void SetInterest(string topic) => interest = topic;
        public string GetInterest() => interest;

        public string GetPersonalisedNote(string currentTopic)
        {
            if (!string.IsNullOrEmpty(interest) &&
                currentTopic.Contains(interest, StringComparison.OrdinalIgnoreCase))
            {
                return $" As someone interested in {interest}, this is especially relevant for you!";
            }
            return string.Empty;
        }
    }
}