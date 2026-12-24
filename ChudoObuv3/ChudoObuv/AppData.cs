using System.Collections.Generic;

namespace ChudoObuv
{
    // Общие данные приложения: одна база, вошедший пользователь и собираемый заказ.
    // static — значит, существует в одном экземпляре и доступно из любого окна: AppData.Db, AppData.CurrentUser.
    public static class AppData
    {
        public static ChudoObuvEntities Db = new ChudoObuvEntities();

        // null — вошёл гость
        public static User CurrentUser;

        // Позиции заказа, который пользователь сейчас собирает (ещё не сохранён в базе)
        public static List<OrderItem> Cart = new List<OrderItem>();

        public static bool IsGuest
        {
            get { return CurrentUser == null; }
        }

        public static bool IsAdmin
        {
            get { return CurrentUser != null && CurrentUser.Role.Name == "Администратор"; }
        }

        public static bool IsManager
        {
            get { return CurrentUser != null && CurrentUser.Role.Name == "Менеджер"; }
        }

        public static string UserFullName
        {
            get
            {
                if (CurrentUser == null)
                {
                    return "Гость";
                }
                return CurrentUser.FullName;
            }
        }
    }
}
