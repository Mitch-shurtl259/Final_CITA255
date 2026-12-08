namespace Final
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("Curry", typeof(Curry));
            Routing.RegisterRoute("Yaxel", typeof(Yaxel));
            Routing.RegisterRoute("Santos", typeof(Santos));
            Routing.RegisterRoute("Green", typeof(Green));
            Routing.RegisterRoute("Podz", typeof(Podz));
        }
    }
}
