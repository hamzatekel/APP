using MODEL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace MODEL.Entities
{
    public class Category
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } // Örn: Maaş, Market, Fatura
        public TransactionType Type { get; set; }

        // Navigation Property
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
