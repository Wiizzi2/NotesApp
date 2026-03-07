
namespace NotesApp
{
    public partial class MainPage : ContentPage
    {
        string caminho = FileSystem.AppDataDirectory;
        string arquivo = "arquivo1.txt";

        public MainPage()
        {
            InitializeComponent();
            if (File.Exists(Path.Combine(caminho, arquivo)))
            {
                string content = File.ReadAllText(Path.Combine(caminho, arquivo));
                Arquivoeditor.Text = content;
            }
        }
   

        private void SaveButton_Clicked(object sender, EventArgs e)
        {
            int contador = 1;
            string texto = Arquivoeditor.Text;
            string caminho = FileSystem.AppDataDirectory;
            string arquivo = $"arquivo{contador}.txt";
            File.WriteAllText(Path.Combine(caminho, arquivo), texto);
            while (File.Exists(caminho))
            {
                contador++;
                arquivo = $"arquivo{contador}.txt";
                caminho = Path.Combine(caminho, arquivo);
            }
            Arquivoeditor.Text = "";
        
        
        
        }
        private void ReadButton_Clicked(object sender, EventArgs e)
        {
            string content = File.ReadAllText(Path.Combine(caminho, arquivo));
            Arquivoeditor.Text = content;
        }
 



        private void DeleteButton_Clicked(object sender, EventArgs e)
        {
            File.Delete(Path.Combine(caminho, arquivo));
            Arquivoeditor.Text = "Arquivo deletado com sucesso!";
        }

        private void ConcatenateButton_Clicked(object sender, EventArgs e)
        {

        }
    }
}
