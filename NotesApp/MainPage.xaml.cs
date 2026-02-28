namespace NotesApp
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void SaveButton_Clicked(object sender, EventArgs e)
        {
            string texto = Arquivoeditor.Text;
            string caminho = FileSystem.AppDataDirectory;
            string arquivo = "arquivo.txt";
            File.WriteAllText(Path.Combine(caminho, arquivo), texto);
        }

        private void ClearButton_Clicked(object sender, EventArgs e)
        {

        }
    }
}
