using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace ConcursoPreguntasApp
{
    public partial class PreguntaWindow : Window
    {
        private readonly List<Participante> _participantes;
        private readonly Pregunta? _pregunta;

        public PreguntaWindow(List<Participante> participantes)
        {
            InitializeComponent();
            _participantes = participantes;

            // Validar que la lista de preguntas no sea null ni vacía
            if (MainWindow.Preguntas != null && MainWindow.Preguntas.Count > 0)
            {
                _pregunta = MainWindow.Preguntas[0];
                PreguntaText.Text = _pregunta.Enunciado;
                // Eliminar la pregunta usada si no quieres que se repita
                MainWindow.Preguntas.RemoveAt(0);
            }
            else
            {
                PreguntaText.Text = "No hay preguntas registradas.";
            }
        }

        // Se dispara cuando se presiona cualquier tecla
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            int index = -1;
            switch (e.Key)
            {
                case Key.D1: index = 0; break;
                case Key.D2: index = 1; break;
                case Key.D3: index = 2; break;
                case Key.D4: index = 3; break;
                default:
                    MessageBox.Show("Tecla no asignada a ningún jugador");
                    return;
            }
            SumarPunto(index);
        }

        private void SumarPunto(int indexParticipante)
        {
            if (indexParticipante >= 0 && indexParticipante < _participantes.Count)
            {
                _participantes[indexParticipante].Puntos++;
                MessageBox.Show($"{_participantes[indexParticipante].Nombre} contestará la pregunta.");
            }
            else
            {
                MessageBox.Show("No hay participante asignado a esa tecla.");
            }

            this.Close();
        }
    }
}