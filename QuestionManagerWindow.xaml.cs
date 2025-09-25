using System.Windows;

namespace ConcursoPreguntasApp
{
    public partial class QuestionsManagerWindow : Window
    {
        public QuestionsManagerWindow()
        {
            InitializeComponent();

            // Cargar preguntas existentes en el ListBox
            QuestionsList.ItemsSource = MainWindow.Preguntas;

            AddButton.Click += AddButton_Click;
            RemoveButton.Click += RemoveButton_Click;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Pedimos el enunciado y la respuesta de manera simple
            var enunciado = Microsoft.VisualBasic.Interaction.InputBox(
                "Escriba la pregunta:", "Nueva Pregunta", "");

            if (!string.IsNullOrWhiteSpace(enunciado))
            {
                var respuesta = Microsoft.VisualBasic.Interaction.InputBox(
                    "Escriba la respuesta:", "Nueva Pregunta", "");

                MainWindow.Preguntas.Add(new Pregunta
                {
                    Enunciado = enunciado,
                    Respuesta = respuesta
                });

                // Refrescamos manualmente el ListBox
                QuestionsList.Items.Refresh();
            }
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            if (QuestionsList.SelectedItem is Pregunta p)
            {
                MainWindow.Preguntas.Remove(p);
                QuestionsList.Items.Refresh();
            }
        }
    }
}
