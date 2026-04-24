using SimpleLogic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SimpleLogic
{
    
    public class DomainLogic
    {
        string ConnStr;
        public DomainLogic(string ConnStr)
        {
            this.ConnStr = ConnStr;
        }
        public Table GetTable(int tableId)
        {
            using var context = new RestaurantContext(ConnStr);
            return context.Tables.Where(t => t.Id == tableId).Single();
        }
        public void AddTable(int tableId)
        {
            using var context = new RestaurantContext(ConnStr);
            context.Tables.Add(new Table { Id = tableId, Status = 0 });
            context.SaveChanges();
        }

        public void DeleteTable(int tableId)
        {
            using var context = new RestaurantContext(ConnStr);
            context.Tables.Remove(new Table { Id = tableId, Status = 0 });
            context.SaveChanges();
        }
    }
}
