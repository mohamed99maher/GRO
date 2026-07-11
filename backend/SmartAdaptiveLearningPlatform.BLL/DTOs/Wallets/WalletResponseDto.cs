using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class WalletResponseDto
    {
        public string FullName { get; set; } = string.Empty;

        public decimal TotalRevenue { get; set; }

        public decimal CurrentBalance { get; set; }

        public decimal TotalEarnings { get; set; }

        public decimal TodayRevenue { get; set; }
    }
}
