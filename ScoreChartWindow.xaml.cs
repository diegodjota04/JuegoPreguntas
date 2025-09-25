using System.Windows;

namespace ConcursoPreguntasApp
{
    public partial class ScoreChartWindow : Window
    {
        private readonly List<Participante> _participantes;

        public ScoreChartWindow(List<Participante> participantes)
        {
            InitializeComponent();
            _participantes = participantes;
            CargarGrafico();
        }

        private void CargarGrafico()
        {
            if (_participantes == null || _participantes.Count == 0)
                return;

            try
            {
                // Limpiar el host si ya tiene un gráfico
                if (ChartHost.Child != null)
                {
                    ChartHost.Child.Dispose();
                    ChartHost.Child = null;
                }

                var chart = new Chart();
                chart.Dock = System.Windows.Forms.DockStyle.Fill;
                chart.ChartAreas.Add(new ChartArea("Default"));

                var series = new Series
                {
                    ChartType = SeriesChartType.Column,
                    IsValueShownAsLabel = true
                };

                foreach (var p in _participantes)
                {
                    series.Points.AddXY(p.Nombre, p.Puntos);
                }

                chart.Series.Add(series);
                chart.Titles.Add("Puntaje de Participantes");

                ChartHost.Child = chart;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el gráfico: " + ex.Message);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            if (ChartHost.Child is Chart chart)
                chart.Dispose();
            base.OnClosed(e);
        }
    }
}