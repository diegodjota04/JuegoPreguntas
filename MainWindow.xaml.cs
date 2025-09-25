using System.Collections.Generic;
using System.Windows;

namespace ConcursoPreguntasApp
{
    public partial class MainWindow : Window
    {
        // Lista global de participantes
        public List<Participante> Participantes { get; set; }

        // Lista global de preguntas (temporal - luego se gestionará desde una ventana aparte)
        public static List<Pregunta> Preguntas { get; set; } = new List<Pregunta>();

        public MainWindow()
        {
            InitializeComponent();

            // Inicializamos los 4 participantes
            Participantes = new List<Participante>
            {
                new Participante { Nombre = "Jugador 1", Puntos = 0 },
                new Participante { Nombre = "Jugador 2", Puntos = 0 },
                new Participante { Nombre = "Jugador 3", Puntos = 0 },
                new Participante { Nombre = "Jugador 4", Puntos = 0 }
            };

            // Mostramos los participantes en el ItemsControl
            ParticipantsList.ItemsSource = Participantes;

            StartRoundButton.Click += StartRoundButton_Click;
            ManageQuestionsButton.Click += ManageQuestionsButton_Click;
            ShowChartButton.Click += ShowChartButton_Click;
        }

        private void StartRoundButton_Click(object sender, RoutedEventArgs e)
        {
            // Abrimos la ventana de pregunta
            //var preguntaWindow = new PreguntaWindow(Participantes);
            MessageBox.Show("Aquí se abriría la ventana correspondiente");

            preguntaWindow.ShowDialog();
        }

        private void ManageQuestionsButton_Click(object sender, RoutedEventArgs e)
        {
            // Abrimos la ventana para gestionar preguntas (la crearemos luego)
            //var managerWindow = new QuestionsManagerWindow();
            MessageBox.Show("Aquí se abriría la ventana correspondiente");

            managerWindow.ShowDialog();
        }

        private void ShowChartButton_Click(object sender, RoutedEventArgs e)
        {
            // Abrimos la ventana de gráfica (la crearemos luego)
            //var chartWindow = new ScoreChartWindow(Participantes);
            MessageBox.Show("Aquí se abriría la ventana correspondiente");

            chartWindow.ShowDialog();
        }
    }
}
