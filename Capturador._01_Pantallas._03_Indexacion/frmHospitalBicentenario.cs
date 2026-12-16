using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Capturador._03_Datos;
using Capturador._04_Entidades;
using PdfiumViewer;

namespace Capturador._01_Pantallas._03_Indexacion
{
	public partial class frmHospitalBicentenario : Form
	{
		private const int CD_PROYECTO = 9;
		private const int CD_ESTADO_FINALIZADO = 4;
		private const string NOMBRE_INDEX = "INDEX.DAT";

		private eUsuario oUsuarioLogueado = new eUsuario();
		private DataTable tablaLotes;
		private string rutaCarpetaSalida = string.Empty;
		private string rutaOCRMyPDF;

		public frmHospitalBicentenario(eUsuario pUsuario)
		{
			InitializeComponent();
			oUsuarioLogueado = pUsuario;
		}

		private void frmHospitalBicentenario_Load(object sender, EventArgs e)
		{
			try
			{
				rutaCarpetaSalida = ObtenerRutaCarpetaSalida();
				txtCarpetaSalida.Text = rutaCarpetaSalida;
				CargarLotes();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		#region Datos

		private string ObtenerRutaCarpetaSalida()
		{
			using (SqlConnection oCon = ConexionSQL.ObtenerConexion())
			using (SqlCommand oCom = oCon.CreateCommand())
			{
				oCom.CommandText = "SELECT dsRutaUltimaCarpetaSalida FROM [dbo].[TD_PROYECTO_CONFIGURACION] WHERE cdProyecto=@cdProyecto";
				oCom.Parameters.Add("@cdProyecto", SqlDbType.Int).Value = CD_PROYECTO;
				object valor = oCom.ExecuteScalar();
				return valor == null || valor == DBNull.Value ? string.Empty : valor.ToString();
			}
		}

		private void ActualizarRutaCarpetaSalida(string pRuta)
		{
			using (SqlConnection oCon = ConexionSQL.ObtenerConexion())
			using (SqlCommand oCom = oCon.CreateCommand())
			{
				oCom.CommandText = "UPDATE [dbo].[TD_PROYECTO_CONFIGURACION] SET dsRutaUltimaCarpetaSalida=@ruta WHERE cdProyecto=@cdProyecto";
				oCom.Parameters.Add("@ruta", SqlDbType.VarChar).Value = pRuta;
				oCom.Parameters.Add("@cdProyecto", SqlDbType.Int).Value = CD_PROYECTO;
				oCom.ExecuteNonQuery();
			}
		}

		private void CargarLotes()
		{
			DataTable tabla = new DataTable();
			using (SqlConnection oCon = ConexionSQL.ObtenerConexion())
			using (SqlCommand oCom = oCon.CreateCommand())
			{
				oCom.CommandText = "SELECT * FROM VW_LOTES WHERE cdProyecto=@cdProyecto AND cdEstado=2";
				oCom.Parameters.Add("@cdProyecto", SqlDbType.Int).Value = CD_PROYECTO;
				using (SqlDataAdapter adapter = new SqlDataAdapter(oCom))
				{
					adapter.Fill(tabla);
				}
			}

			DataColumn colSel = new DataColumn("Seleccionar", typeof(bool)) { DefaultValue = false };
			tabla.Columns.Add(colSel);
			colSel.SetOrdinal(0);
			foreach (DataRow fila in tabla.Rows)
			{
				fila["Seleccionar"] = false;
			}

			tablaLotes = tabla;
			dgvLotes.DataSource = tablaLotes;
			foreach (DataGridViewColumn col in dgvLotes.Columns)
			{
				col.ReadOnly = col.Name != "Seleccionar";
			}
			dgvLotes.Columns["Seleccionar"].Width = 70;
			dgvLotes.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells);
		}

		private void FinalizarLote(int pCdLote, string pRutaSalida)
		{
			dLote.modificarLote(oUsuarioLogueado, pCdLote, CD_ESTADO_FINALIZADO, oUsuarioLogueado.cdUsuario, CD_PROYECTO, pRutaSalida);
		}

		#endregion

		#region Eventos

		private void btnSeleccionarTodos_Click(object sender, EventArgs e)
		{
			MarcarTodos(true);
		}

		private void btnDeseleccionarTodos_Click(object sender, EventArgs e)
		{
			MarcarTodos(false);
		}

		private void MarcarTodos(bool pValor)
		{
			if (tablaLotes == null) return;
			dgvLotes.EndEdit();
			foreach (DataRow fila in tablaLotes.Rows)
			{
				fila["Seleccionar"] = pValor;
			}
		}

		private void btnSeleccionarCarpetaSalida_Click(object sender, EventArgs e)
		{
			using (FolderBrowserDialog dialogo = new FolderBrowserDialog())
			{
				dialogo.Description = "Seleccionar la carpeta de salida";
				dialogo.ShowNewFolderButton = true;
				if (!string.IsNullOrWhiteSpace(rutaCarpetaSalida) && Directory.Exists(rutaCarpetaSalida))
				{
					dialogo.SelectedPath = rutaCarpetaSalida;
				}
				if (dialogo.ShowDialog() != DialogResult.OK) return;

				try
				{
					ActualizarRutaCarpetaSalida(dialogo.SelectedPath);
					rutaCarpetaSalida = dialogo.SelectedPath;
					txtCarpetaSalida.Text = rutaCarpetaSalida;
				}
				catch (Exception ex)
				{
					MessageBox.Show("No se pudo guardar la carpeta de salida: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		private async void btnProcesar_Click(object sender, EventArgs e)
		{
			dgvLotes.EndEdit();
			if (tablaLotes == null) return;

			List<DataRow> seleccionados = tablaLotes.Rows.Cast<DataRow>()
				.Where(r => r["Seleccionar"] != DBNull.Value && (bool)r["Seleccionar"]).ToList();

			if (seleccionados.Count == 0)
			{
				MessageBox.Show("Debe seleccionar al menos un lote.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			if (string.IsNullOrWhiteSpace(rutaCarpetaSalida))
			{
				MessageBox.Show("Debe seleccionar la carpeta de salida.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			List<string> ubicaciones;
			try
			{
				rutaOCRMyPDF = BuscarOCRMyPDF(out ubicaciones);
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is System.Security.SecurityException)
			{
				MessageBox.Show("No se pudo buscar OCRmyPDF: " + ex.Message, "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			if (string.IsNullOrEmpty(rutaOCRMyPDF))
			{
				MessageBox.Show("No se encontró ocrmypdf.exe. Ubicaciones revisadas:" + Environment.NewLine +
					string.Join(Environment.NewLine, ubicaciones) + Environment.NewLine + Environment.NewLine +
					"Instale OCRmyPDF o agregue su carpeta Scripts al PATH y reinicie Capturador.",
					"Dependencias faltantes", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			SetControlesHabilitados(false);
			progressBar1.Minimum = 0;
			progressBar1.Maximum = 1;
			progressBar1.Value = 0;

			List<string> errores = new List<string>();
			List<LoteValidado> validados = new List<LoteValidado>();
			int correctos = 0;
			string salida = rutaCarpetaSalida;

			// Fase 1: control de todos los INDEX.DAT de los lotes seleccionados
			lblEstado.Text = "Validando INDEX.DAT de los lotes seleccionados...";
			foreach (DataRow fila in seleccionados)
			{
				int cdLote = Convert.ToInt32(fila["cdLote"]);
				string nombreLote = fila["dsNombreLote"].ToString();
				string rutaOrigen = ObtenerRutaOrigen(fila);
				try
				{
					List<string> erroresLote = await Task.Run(() =>
					{
						List<string> res = ValidarLote(nombreLote, rutaOrigen, out LoteValidado lote);
						if (lote != null) { lote.CdLote = cdLote; validados.Add(lote); }
						return res;
					});
					if (erroresLote.Count > 0)
					{
						errores.Add("Lote " + nombreLote + ":" + Environment.NewLine + "   - " + string.Join(Environment.NewLine + "   - ", erroresLote));
					}
				}
				catch (Exception ex)
				{
					errores.Add("Lote " + nombreLote + ": " + ex.Message);
				}
			}

			if (errores.Count > 0)
			{
				string pregunta = "Se encontraron errores en la validación:" + Environment.NewLine + Environment.NewLine +
					string.Join(Environment.NewLine, errores) + Environment.NewLine + Environment.NewLine +
					(validados.Count > 0 ? "¿Desea procesar solo los " + validados.Count + " lote(s) sin errores?" : "No hay lotes válidos para procesar.");
				if (validados.Count == 0)
				{
					MessageBox.Show(pregunta, "Errores de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					lblEstado.Text = string.Empty;
					SetControlesHabilitados(true);
					return;
				}
				if (MessageBox.Show(pregunta, "Errores de validación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
				{
					lblEstado.Text = string.Empty;
					SetControlesHabilitados(true);
					return;
				}
				errores.Clear();
			}

			// Fase 2: OCR y generación de salida, progreso por archivo
			progressBar1.Maximum = Math.Max(1, validados.Sum(v => v.RutasPdf.Count));
			int archivosProcesados = 0;
			int totalArchivos = progressBar1.Maximum;
			Progress<int> progreso = new Progress<int>(n =>
			{
				archivosProcesados += n;
				if (archivosProcesados <= progressBar1.Maximum) progressBar1.Value = archivosProcesados;
				lblEstado.Text = "Archivos procesados: " + archivosProcesados + " de " + totalArchivos;
			});

			foreach (LoteValidado lote in validados)
			{
				try
				{
					List<string> erroresLote = await Task.Run(() => ProcesarOCRLote(lote, salida, progreso));
					if (erroresLote.Count > 0)
					{
						errores.Add("Lote " + lote.Nombre + ":" + Environment.NewLine + "   - " + string.Join(Environment.NewLine + "   - ", erroresLote));
					}
					else
					{
						FinalizarLote(lote.CdLote, Path.Combine(salida, lote.Nombre));
						correctos++;
					}
				}
				catch (Exception ex)
				{
					errores.Add("Lote " + lote.Nombre + ": " + ex.Message);
				}
			}

			lblEstado.Text = string.Empty;
			SetControlesHabilitados(true);

			try { CargarLotes(); } catch { }

			if (errores.Count > 0)
			{
				MessageBox.Show("Lotes procesados correctamente: " + correctos + Environment.NewLine + Environment.NewLine +
					"Errores:" + Environment.NewLine + string.Join(Environment.NewLine, errores),
					"Proceso finalizado con errores", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
			else
			{
				MessageBox.Show("Se procesaron " + correctos + " lote(s) correctamente.", "Proceso finalizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
		}

		private void SetControlesHabilitados(bool pHabilitado)
		{
			btnProcesar.Enabled = pHabilitado;
			btnSeleccionarTodos.Enabled = pHabilitado;
			btnDeseleccionarTodos.Enabled = pHabilitado;
			btnSeleccionarCarpetaSalida.Enabled = pHabilitado;
			dgvLotes.Enabled = pHabilitado;
		}

		#endregion

		#region Procesamiento

		private string ObtenerRutaOrigen(DataRow pFila)
		{
			foreach (string columna in new[] { "dsRutaLoteFinal", "dsRutaLote" })
			{
				if (pFila.Table.Columns.Contains(columna) && pFila[columna] != DBNull.Value)
				{
					string ruta = pFila[columna].ToString();
					if (!string.IsNullOrWhiteSpace(ruta) && File.Exists(Path.Combine(ruta, NOMBRE_INDEX)))
					{
						return ruta;
					}
				}
			}
			return pFila.Table.Columns.Contains("dsRutaLote") ? pFila["dsRutaLote"].ToString() : string.Empty;
		}

		private class LoteValidado
		{
			public int CdLote;
			public string Nombre;
			public List<string[]> Registros = new List<string[]>();
			public List<string> RutasPdf = new List<string>();
		}

		private List<string> ValidarLote(string pNombreLote, string pRutaOrigen, out LoteValidado pLote)
		{
			pLote = null;
			List<string> errores = new List<string>();
			string rutaIndex = Path.Combine(pRutaOrigen, NOMBRE_INDEX);

			if (!File.Exists(rutaIndex))
			{
				errores.Add("No existe el archivo " + NOMBRE_INDEX + " en " + pRutaOrigen);
				return errores;
			}

			string[] lineas = File.ReadAllLines(rutaIndex, Encoding.Default).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
			if (lineas.Length == 0)
			{
				errores.Add("El archivo " + NOMBRE_INDEX + " está vacío.");
				return errores;
			}

			List<string[]> registros = new List<string[]>();
			List<string> rutasPdf = new List<string>();
			HashSet<string> historias = new HashSet<string>();
			Regex regexHistoria = new Regex(@"^1926\d{8}$");

			for (int i = 0; i < lineas.Length; i++)
			{
				int nroLinea = i + 1;
				string[] columnas = lineas[i].Split(';').Select(c => c.Trim().Trim('"')).ToArray();
				if (columnas.Length < 6)
				{
					errores.Add("Línea " + nroLinea + ": se esperaban 6 columnas y hay " + columnas.Length + ".");
					continue;
				}

				string nombrePdf = columnas[2];
				string archivoPdf = Path.HasExtension(nombrePdf) ? nombrePdf : nombrePdf + ".pdf";
				string rutaPdf = Path.Combine(pRutaOrigen, archivoPdf);

				if (!File.Exists(rutaPdf))
				{
					errores.Add("Línea " + nroLinea + ": no existe el archivo PDF " + archivoPdf);
				}
				else
				{
					try
					{
						int paginasReales;
						using (PdfDocument pdf = PdfDocument.Load(rutaPdf))
						{
							paginasReales = pdf.PageCount;
						}
						if (!int.TryParse(columnas[3], out int paginasIndex) || paginasIndex != paginasReales)
						{
							columnas[3] = paginasReales.ToString("D10");
						}
					}
					catch (Exception ex)
					{
						errores.Add("Línea " + nroLinea + ": no se pudo leer el PDF " + archivoPdf + " (" + ex.Message + ")");
					}
				}

				string historia = columnas[4];
				if (!regexHistoria.IsMatch(historia))
				{
					errores.Add("Línea " + nroLinea + ": la historia clínica '" + historia + "' debe tener 12 dígitos y comenzar con 1926.");
				}
				else if (!historias.Add(historia))
				{
					errores.Add("Línea " + nroLinea + ": la historia clínica '" + historia + "' está repetida en el INDEX.DAT.");
				}

				registros.Add(columnas);
				rutasPdf.Add(rutaPdf);
			}

			if (errores.Count > 0) return errores;

			pLote = new LoteValidado { Nombre = pNombreLote, Registros = registros, RutasPdf = rutasPdf };
			return errores;
		}

		private List<string> ProcesarOCRLote(LoteValidado pLote, string pRutaSalida, IProgress<int> pProgreso)
		{
			ConcurrentBag<string> errores = new ConcurrentBag<string>();
			string carpetaLote = Path.Combine(pRutaSalida, pLote.Nombre);
			Directory.CreateDirectory(carpetaLote);

			ParallelOptions opciones = new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) };
			Parallel.For(0, pLote.RutasPdf.Count, opciones, (i, estado) =>
			{
				string origen = pLote.RutasPdf[i];
				string destino = Path.Combine(carpetaLote, Path.GetFileName(origen));
				if (!EjecutarOCRMyPDF(origen, destino, out string salidaConsola))
				{
					errores.Add("Error de OCR en " + Path.GetFileName(origen) + ": " + salidaConsola.Trim());
					estado.Stop();
					return;
				}
				pProgreso.Report(1);
			});

			if (!errores.IsEmpty) return errores.ToList();

			StringBuilder sb = new StringBuilder();
			foreach (string[] reg in pLote.Registros)
			{
				sb.AppendLine(string.Join(";", reg.Select(c => "\"" + c + "\"")));
			}
			File.WriteAllText(Path.Combine(carpetaLote, NOMBRE_INDEX), sb.ToString(), Encoding.Default);

			return new List<string>();
		}

		private static string BuscarOCRMyPDF(out List<string> ubicaciones)
		{
			string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
			string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
			string[] bases =
			{
				Path.Combine(local, "Programs", "Python"),
				Path.Combine(local, "Python"),
				Path.Combine(appData, "Python"),
				Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
				Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
			};
			return BuscarOCRMyPDFEnUbicaciones(bases, Environment.GetEnvironmentVariable("PATH") ?? string.Empty, out ubicaciones);
		}

		private static string BuscarOCRMyPDFEnUbicaciones(IEnumerable<string> bases, string path, out List<string> ubicaciones)
		{
			ubicaciones = new List<string>();
			foreach (string baseRuta in bases.Where(r => !string.IsNullOrWhiteSpace(r)).Distinct(StringComparer.OrdinalIgnoreCase))
			{
				string rutaDirecta = Path.Combine(baseRuta, "Scripts", "ocrmypdf.exe");
				ubicaciones.Add(rutaDirecta);
				if (File.Exists(rutaDirecta)) return rutaDirecta;

				ubicaciones.Add(Path.Combine(baseRuta, "Python*", "Scripts", "ocrmypdf.exe"));
				if (!Directory.Exists(baseRuta)) continue;
				foreach (string dirPython in Directory.GetDirectories(baseRuta, "Python*"))
				{
					string candidato = Path.Combine(dirPython, "Scripts", "ocrmypdf.exe");
					ubicaciones.Add(candidato);
					if (File.Exists(candidato)) return candidato;
				}
			}

			foreach (string dir in path.Split(';'))
			{
				string carpeta = Environment.ExpandEnvironmentVariables(dir.Trim().Trim('"'));
				if (string.IsNullOrWhiteSpace(carpeta)) continue;
				string candidato = Path.Combine(carpeta, "ocrmypdf.exe");
				ubicaciones.Add(candidato);
				if (File.Exists(candidato)) return candidato;
			}

			return null;
		}

		private bool EjecutarOCRMyPDF(string rutaOriginal, string rutaConvertido, out string salidaConsola)
		{
			ProcessStartInfo psi = new ProcessStartInfo
			{
				FileName = rutaOCRMyPDF,
				Arguments = "--language spa --skip-text --jobs 2 --optimize 0 --output-type pdf \"" + rutaOriginal + "\" \"" + rutaConvertido + "\"",
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true
			};
			using (Process process = Process.Start(psi))
			{
				Task<string> tareaStd = process.StandardOutput.ReadToEndAsync();
				Task<string> tareaErr = process.StandardError.ReadToEndAsync();
				process.WaitForExit();
				salidaConsola = tareaStd.Result + Environment.NewLine + tareaErr.Result;
				return process.ExitCode == 0;
			}
		}

		#endregion
	}
}
