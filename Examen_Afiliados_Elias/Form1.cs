using ClosedXML.Excel;
using System.Data;
using System.Threading.Tasks;

namespace Examen_Afiliados_Elias
{
    public partial class Form1 : Form
    {
        private DataTable tablaExcel = new DataTable();
        private DataView listaFiltrada;
        public Form1()
        {
            InitializeComponent();
            FechaInicial.Format = DateTimePickerFormat.Custom;
            FechaInicial.CustomFormat = "dd/MM/yyyy";
            FechaFinal.Format = DateTimePickerFormat.Custom;
            FechaFinal.CustomFormat = "dd/MM/yyyy";
            FechaInicial.Enabled = false;
            FechaFinal.Enabled = false;
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void butCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Excel|*.xlsx;*.xls" };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            string rutaArchivo = ofd.FileName;
            NombreArchivo.Text = Path.GetFileName(rutaArchivo);

            butCargar.Enabled = false;
            butCargar.Text = "Cargando...";

            try
            {
                var filas = new System.Collections.Generic.List<DataRow>();

                await System.Threading.Tasks.Task.Run(() =>
                {
                    using (var stream = new FileStream(rutaArchivo, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var workbook = new XLWorkbook(stream))
                    {
                        var worksheet = workbook.Worksheet(1);

                        tablaExcel.Clear();
                        tablaExcel.Columns.Clear();

                        var Encabezado = worksheet.Row(1);
                        foreach (var cell in Encabezado.CellsUsed())
                        {
                            string nombreCol = cell.GetValue<string>().Trim();
                            if (!tablaExcel.Columns.Contains(nombreCol))
                            {
                                if (nombreCol.Equals("FechaAfiliacion", StringComparison.OrdinalIgnoreCase))
                                    tablaExcel.Columns.Add("FechaAfiliacion", typeof(DateTime));
                                else
                                    tablaExcel.Columns.Add(nombreCol);
                            }
                        }
                        foreach (var row in worksheet.RowsUsed().Skip(1))
                        {
                            var filaNueva = tablaExcel.NewRow();
                            for (int i = 0; i < tablaExcel.Columns.Count; i++)
                            {
                                string valor = row.Cell(i + 1).GetValue<string>()?.Trim() ?? "";
                                if (tablaExcel.Columns[i].ColumnName.Equals("FechaAfiliacion", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (DateTime.TryParse(valor, out DateTime fecha))
                                        filaNueva[i] = fecha;
                                    else
                                        filaNueva[i] = DBNull.Value;
                                }
                                else
                                {
                                    filaNueva[i] = valor;
                                }
                            }
                            filas.Add(filaNueva);
                        }
                    }
                });
                foreach (var filaNueva in filas)
                    tablaExcel.Rows.Add(filaNueva);

                listaFiltrada = new DataView(tablaExcel);
                dataGridView1.DataSource = listaFiltrada;

                // Agregar los atributos al combo box estado
                if (tablaExcel.Columns.Contains("Entidad"))
                {
                    Estado.Items.Clear();

                    foreach (var estado in tablaExcel.AsEnumerable()
                        .Select(r => r.Field<string>("Entidad"))
                        .Where(e => !string.IsNullOrEmpty(e))
                        .Distinct()
                        .OrderBy(e => e))
                    {
                        Estado.Items.Add(estado);
                    }
                    if (Estado.Items.Count > 0)
                        Estado.SelectedIndex = 0;
                }
                NumeroAfiliados.Text = tablaExcel.Rows.Count.ToString();


                if (tablaExcel.Columns.Contains("FechaAfiliacion") && tablaExcel.Rows.Count > 0)
                {
                    DateTime minFecha = DateTime.MaxValue;
                    DateTime maxFecha = DateTime.MinValue;

                    foreach (DataRow row in tablaExcel.Rows)
                    {
                        if (row["FechaAfiliacion"] != DBNull.Value)
                        {
                            DateTime fecha = (DateTime)row["FechaAfiliacion"];
                            if (fecha < minFecha) minFecha = fecha;
                            if (fecha > maxFecha) maxFecha = fecha;
                        }
                    }
                    if (minFecha != DateTime.MaxValue && maxFecha != DateTime.MinValue)
                    {
                        FechaInicial.Value = minFecha;
                        FechaFinal.Value = maxFecha;
                        FechaInicial.MinDate = minFecha;
                        FechaFinal.MinDate = minFecha;
                        FechaInicial.MaxDate = maxFecha;
                        FechaFinal.MaxDate = maxFecha;
                    }
                }
                AplicarFiltros();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el archivo: " + ex.Message);
            }
            finally
            {
                butCargar.Enabled = true;
                butCargar.Text = "Cargar Excel";
            }
        }
        private void AplicarFiltros()
        {
            if (listaFiltrada == null) return;

            string filtro = "";
            if (Municipio.SelectedItem != null && Municipio.SelectedItem.ToString() != "Ninguno")
            {
                filtro = $"MUNICIPIO = '{Municipio.SelectedItem.ToString().Replace("'", "''")}'";
            }

            // Filtro por fecha
            if (Filtro.Checked && tablaExcel.Columns.Contains("FECHA_AFILIACION"))
            {
                DateTime inicio = FechaInicial.Value;
                DateTime fin = FechaFinal.Value;

                if (inicio <= fin)
                {
                    string filtroFecha = $"FECHA_AFILIACION >= #{inicio:MM/dd/yyyy}# AND FECHA_AFILIACION <= #{fin:MM/dd/yyyy}#";
                    if (filtro != "") filtro += " AND ";
                    filtro += filtroFecha;
                }
            }

            listaFiltrada.RowFilter = filtro;
            dataGridView1.DataSource = listaFiltrada;
            NumeroAfiliados.Text = listaFiltrada.Count.ToString();

        }

        private void butBorrar_Click(object sender, EventArgs e)
        {
            NombreArchivo.Text = "";
            NumeroAfiliados.Text = "0";

            Estado.Items.Clear();
            Municipio.Items.Clear();

            dataGridView1.DataSource = null;
            tablaExcel.Clear();
            tablaExcel.Columns.Clear();
            listaFiltrada = null;

            FechaInicial.Value = DateTime.Today;
            FechaFinal.Value = DateTime.Today;
        }

        private void Filtro_CheckedChanged(object sender, EventArgs e)
        {
            FechaInicial.Enabled = Filtro.Checked;
            FechaFinal.Enabled = Filtro.Checked;
            AplicarFiltros();

        }
    }
}


