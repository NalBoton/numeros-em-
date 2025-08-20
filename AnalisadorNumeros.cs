// AnalisadorNumeros.cs
// Projeto WinForms (.NET 8) sem Designer, cria UI e gráficos por código.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace AnalisadorNumeros
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    public class MainForm : Form
    {
        private readonly List<int> numeros = new();

        private TextBox txtNumero;
        private Button btnAdicionar;
        private Button btnAnalisar;
        private Label lblStatus;
        private RichTextBox rtbResultado;
        private Chart chartBarras;
        private Chart chartPizza;

        public MainForm()
        {
            Text = "Analisador de Sequência de 20 Números";
            MinimumSize = new Size(980, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ColorTranslator.FromHtml("#f5f5f5");

            // Layout base
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(16),
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
            Controls.Add(root);

            // Cabeçalho
            var lblTitulo = new Label
            {
                Text = "Analisador de Sequência de 20 Números",
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 51, 51),
                AutoSize = true,
                Dock = DockStyle.Fill
            };

            // Área de entrada
            var entradaPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                WrapContents = false
            };

            var lblInstru = new Label
            {
                Text = "Digite números entre 0 e 100:",
                AutoSize = true,
                Margin = new Padding(0, 8, 8, 0)
            };

            txtNumero = new TextBox
            {
                Width = 100,
                Margin = new Padding(0, 4, 8, 0)
            };

            btnAdicionar = new Button
            {
                Text = "Adicionar",
                AutoSize = true,
                BackColor = Color.FromArgb(0x4C, 0xAF, 0x50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 2, 8, 0)
            };
            btnAdicionar.Click += (_, __) => AdicionarNumero();

            btnAnalisar = new Button
            {
                Text = "Analisar",
                AutoSize = true,
                BackColor = Color.FromArgb(0x4C, 0xAF, 0x50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 2, 8, 0)
            };
            btnAnalisar.Click += (_, __) => Analisar();

            lblStatus = new Label
            {
                AutoSize = true,
                ForeColor = Color.FromArgb(51, 51, 51),
                Margin = new Padding(8, 8, 0, 0)
            };

            entradaPanel.Controls.Add(lblInstru);
            entradaPanel.Controls.Add(txtNumero);
            entradaPanel.Controls.Add(btnAdicionar);
            entradaPanel.Controls.Add(btnAnalisar);
            entradaPanel.Controls.Add(lblStatus);

            // Resultados (texto)
            rtbResultado = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                Margin = new Padding(0, 8, 8, 8)
            };

            var resultadosGroup = WrapGroupBox("Resultados", rtbResultado);

            // Gráfico de barras (repetições)
            chartBarras = new Chart { Dock = DockStyle.Fill, BackColor = Color.White };
            var areaBarras = new ChartArea("AreaBarras")
            {
                AxisX = { Title = "Número", IntervalAutoMode = IntervalAutoMode.VariableCount },
                AxisY = { Title = "Ocorrências", Interval = 1 }
            };
            chartBarras.ChartAreas.Add(areaBarras);
            var seriesBarras = new Series("Ocorrências")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };
            chartBarras.Series.Add(seriesBarras);
            var barrasGroup = WrapGroupBox("Gráfico de Repetições", chartBarras);

            // Gráfico de pizza (porcentagem repetidos)
            chartPizza = new Chart { Dock = DockStyle.Fill, BackColor = Color.White };
            var areaPizza = new ChartArea("AreaPizza");
            chartPizza.ChartAreas.Add(areaPizza);
            var seriesPizza = new Series("Distribuicao")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
            };
            chartPizza.Series.Add(seriesPizza);
            var pizzaGroup = WrapGroupBox("Gráfico de Porcentagem (Soma Repetidos)", chartPizza);

            // Montagem no grid
            root.Controls.Add(lblTitulo, 0, 0);
            root.SetColumnSpan(lblTitulo, 2);
            root.Controls.Add(entradaPanel, 0, 1);
            root.SetColumnSpan(entradaPanel, 2);
            root.Controls.Add(resultadosGroup, 0, 2);
            root.Controls.Add(barrasGroup, 1, 1);
            root.Controls.Add(pizzaGroup, 1, 2);
        }

        private GroupBox WrapGroupBox(string title, Control inner)
        {
            var group = new GroupBox
            {
                Text = title,
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                ForeColor = Color.FromArgb(51, 51, 51)
            };
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            panel.Controls.Add(inner);
            inner.Dock = DockStyle.Fill;
            group.Controls.Add(panel);
            return group;
        }

        private void AdicionarNumero()
        {
            if (!int.TryParse(txtNumero.Text.Trim(), out int num))
            {
                lblStatus.Text = "Número inválido! Digite entre 0 e 100.";
                txtNumero.Clear();
                txtNumero.Focus();
                return;
            }

            if (num < 0 || num > 100)
            {
                lblStatus.Text = "Número inválido! Digite entre 0 e 100.";
                txtNumero.Clear();
                txtNumero.Focus();
                return;
            }

            if (numeros.Count >= 20)
            {
                lblStatus.Text = "Já foram inseridos 20 números.";
                txtNumero.Clear();
                txtNumero.Focus();
                return;
            }

            numeros.Add(num);
            lblStatus.Text = $"Número {num} adicionado. ({numeros.Count}/20)";
            txtNumero.Clear();
            txtNumero.Focus();
        }

        private void Analisar()
        {
            if (numeros.Count < 20)
            {
                lblStatus.Text = "Digite todos os 20 números antes de analisar.";
                return;
            }

            var original = numeros.ToList();
            var ordenados = numeros.OrderByDescending(x => x).ToList();

            int somaTotal = numeros.Sum();
            int maior = numeros.Max();
            int menor = numeros.Min();

            var contagem = new Dictionary<int, int>();
            foreach (var n in numeros)
            {
                contagem[n] = contagem.TryGetValue(n, out int c) ? c + 1 : 1;
            }

            var repetidos = contagem.Where(kv => kv.Value > 1)
                                    .Select(kv => kv.Key)
                                    .OrderByDescending(x => x)
                                    .ToList();

            int somaRepetidos = repetidos.Sum(v => v * contagem[v]);
            double porcentagemRepetidos = somaTotal == 0 ? 0 : (somaRepetidos * 100.0 / somaTotal);

            var sb = new StringBuilder();
            sb.AppendLine("Resultados");
            sb.AppendLine();
            sb.AppendLine($"Sequência Original: {string.Join(", ", original)}");
            sb.AppendLine($"Ordenados (decrescente): {string.Join(", ", ordenados)}");
            sb.AppendLine($"Soma Total: {somaTotal}");
            sb.AppendLine($"Maior: {maior} | Menor: {menor}");
            sb.AppendLine($"Números Repetidos: {(repetidos.Any() ? string.Join(", ", repetidos) : "Nenhum")}");
            sb.AppendLine($"Soma dos Repetidos: {somaRepetidos}");
            sb.AppendLine($"Porcentagem dos Repetidos: {porcentagemRepetidos:F2}%");

            rtbResultado.Clear();
            rtbResultado.Text = sb.ToString();

            var sB = chartBarras.Series[0];
            sB.Points.Clear();
            foreach (var kv in contagem.OrderBy(k => k.Key))
            {
                var p = sB.Points.AddXY(kv.Key, kv.Value);
                p.AxisLabel = kv.Key.ToString();
                p.Label = kv.Value.ToString();
                p.ToolTip = $"Número {kv.Key}: {kv.Value} ocorrência(s)";
            }
            chartBarras.ChartAreas[0].RecalculateAxesScale();

            var sP = chartPizza.Series[0];
            sP.Points.Clear();
            int outros = somaTotal - somaRepetidos;
            var p1 = sP.Points.AddY(somaRepetidos);
            p1.LegendText = "Soma Repetidos";
            p1.Label = "#VALY";
            var p2 = sP.Points.AddY(outros);
            p2.LegendText = "Outros";
            p2.Label = "#VALY";
        }
    }
}
