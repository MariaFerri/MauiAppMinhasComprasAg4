using MauiAppMinhasCompras.Helpers;

namespace MauiAppMinhasCompras
{
    public partial class App : Application
    {
        static SQLiteDatabaseHelper _db;
        //para que o banco de dados seja o único em toda a aplicação, configuramos um singleton. Então o aplicativo sempre terá somente 1 instância do banco, que será criada automaticamente//
        public static SQLiteDatabaseHelper Db
        {
            get
            {
                if(_db == null)
                {
                    string path = Path.Combine(
                        Environment.GetFolderPath(
                            Environment.SpecialFolder.LocalApplicationData),
                        "banco_sqlite_compras.db3");
                    // cria a instância única
                    _db = new SQLiteDatabaseHelper(path);
                }
                // retorna sempre a mesma instância
                return _db;
            }
        }

        public App()
        {
            InitializeComponent();

            //MainPage = new AppShell();
            MainPage = new NavigationPage(new Views.ListaProduto());
        }
    }
}
