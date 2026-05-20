namespace SecurityBot.Security
{
    public class MessageSecurityAnalyzer
    {
        public static int CalculateRiskScore(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return 0;

            int score = 0;

            var lower = message.ToLower();

            // OTP / phishing keywords
            string[] phishingKeywords =
            {
            "otp",
            "login code",
            "verification code",
            "confirm account",
            "telegram support",
            "security check",
            "send code",
            "2fa",
            "password reset"
        };

            foreach (var keyword in phishingKeywords)
            {
                if (lower.Contains(keyword))
                    score += 30;
            }

            // Suspicious domains
            string[] suspiciousDomains =
            {
            "bit.ly",
            "tinyurl",
            "t.me/",
            "telegramverify",
            "freecrypto",
            "airdrop"
        };

            foreach (var domain in suspiciousDomains)
            {
                if (lower.Contains(domain))
                    score += 40;
            }

            // Excessive links
            if (lower.Contains("http://") || lower.Contains("https://"))
                score += 20;

            return score;
        }
    }
}
