using Samverket.Datalager.Kontext;
using System.Windows;

namespace Samverket.Presentation
{

    public partial class HuvudMeny : Window
    {

        public HuvudMeny()
        {
            InitializeComponent();
            tbhHello.Text = "Välkommen till Samverket 2!";


            // Testa databasanslutning när fönstret öppnas
            //TestaDatabas();
        }
    }
}

/*
 * Ett sätt för att testa databasanslutningen och hämta data när fönstret öppnas.
        private void TestaDatabas()
        {
            try
            {
                using (var db = new SamverketDbContext())
                {
                    // Testa att ansluta till databasen
                    bool canConnect = db.Database.CanConnect();

                    if (canConnect)
                    {
                        // Hämta alla medlemmar (exempel)
                        var medlemmar = db.Medlemmar.ToList();

                        tbhHello.Text = $"Ansluten! Hittade {medlemmar.Count} medlemmar";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Databasfel: {ex.Message}", "Fel",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        */