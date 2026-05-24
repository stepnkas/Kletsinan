namespace Kletsinan.Authorize
{
    public static class AppPermissions
    {
        public static class ProductEdit
        {
            /// <summary>
            /// Право на изменение цены товара
            /// </summary>
            public static readonly string Price =
                "AppPermissions.ProductEdit.Price";

            /// <summary>
            /// Право на изменее количества товара на складе
            /// </summary>
            public static readonly string Quantity =
                "AppPermissions.ProductEdit.Quantity";
        }

        public static class CategoryEdit
        {
            /// <summary>
            /// Право на создание новых категорий
            /// </summary>
            public static readonly string CreateCategory =
                "AppPermissions.CategoryEdit.CreateCategory";

            /// <summary>
            /// Право на создание новых Подкатегорий
            /// </summary>
            public static readonly string CreateSubCategory =
                "AppPermissions.CategoryEdit.CreateSubCategory";

        }
    }
}
