using RestaurantSystem.Menu.API.Data;

namespace RestaurantSystem.Menu.API.Repository
{
    public class WrapperRepository(DBMasterContext context) : IWrapperRepository
    {
        public IMenuRepository? _menu;

        public IMenuRepository Menu
        {
            get
            {
                _menu ??= new MenuRepository(context);
                return _menu;
            }
        }
    }
}