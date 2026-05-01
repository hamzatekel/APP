using MODEL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODEL.Entities
{
    public class Transaction
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid AccountId { get; set; } = Guid.NewGuid();
        public Guid CategoryId { get; set; } = Guid.NewGuid();

        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }

        // Navigation Properties
        public Account Account { get; set; }
        public Category Category { get; set; }
    }
}