using Microsoft.EntityFrameworkCore;
using SimpleLogic.Models;

namespace SimpleLogicTest;

public static class InitUtil
{
    public static void ClearAllTables()
    {
        using var context = new RestaurantContext(MyConfig.ConnStr);
        context.OrderItems.ExecuteDelete();
        context.Orders.ExecuteDelete();
        context.Tables.ExecuteDelete();
        context.Items.ExecuteDelete();
    }
}
