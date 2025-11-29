using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AnalisisProgramacion
{
    public partial class Form1 : Form
    {
        List<long> numeros = new List<long>();
        public Form1()
        {
            InitializeComponent();
            this.btnSelectionSort.Click += new System.EventHandler(this.btnSelectionSort_Click);
            this.btnMergeSort.Click += new System.EventHandler(this.btnMergeSort_Click);
            this.btnJumpSearch.Click += new System.EventHandler(this.btnJumpSearch_Click);
            this.btnInterpolatedSearch.Click += new System.EventHandler(this.btnInterpolatedSearch_Click);
            // Si tienes búsqueda binaria:
            // this.btnBusquedaBinaria.Click += new System.EventHandler(this.btnBusquedaBinaria_Click);
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            btnGenerar.Enabled = false;
            long cant = long.Parse(txtCantidad.Text);
            
            Random rand = new Random();
            numeros.Clear();

            Stopwatch stopwatch = new Stopwatch();
            lblTiempoini.Text = DateTime.Now.ToString("hh:mm:ss");
            stopwatch.Start();
            for (int i = 0; i < cant; i++)
            {
                numeros.Add(rand.Next(100, 500000));

            }
            lstDatos.DataSource = null;
            lstDatos.DataSource = numeros;
            stopwatch.Stop();
            lblTiempoini.Text += " - " + DateTime.Now.ToString("hh:mm:ss");
            lblDuracion.Text = "Duración Generación: " + stopwatch.Elapsed.TotalMilliseconds/1000 + " segundos" 
            ;
            btnGenerar.Enabled = true;
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            long cant = long.Parse(txtCantidad.Text);
            Stopwatch stopwatch = new Stopwatch();
            lblTiempoini.Text = DateTime.Now.ToString("hh:mm:ss");
            stopwatch.Start();

            for(int i = 0; i <cant; i ++)
            {
                for (int  j = i+1; j < cant; j++)
                {
                    if (numeros[i] > numeros[j])
                    {
                        long temp = numeros[i];
                        numeros[i] = numeros[j];
                        numeros[j] = temp;
                    }
                }
            }
            lstOrdenada.DataSource = null;
            lstOrdenada.DataSource = numeros;
            stopwatch.Stop();
            lblTiempoini.Text += " - " + DateTime.Now.ToString("hh:mm:ss");
            lblDuracion.Text += "\nDuración Ordenamiento: " + stopwatch.Elapsed.TotalMilliseconds / 1000 + " segundos";
        }
        
        // Selection Sort
        private void btnSelectionSort_Click(object sender, EventArgs e)
        {
            if (numeros.Count == 0) { MessageBox.Show("Genera los datos primero."); return; }
            var copia = new List<long>(numeros);
            var sw = Stopwatch.StartNew();
            for (int i = 0; i < copia.Count - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < copia.Count; j++)
                    if (copia[j] < copia[min]) min = j;
                if (min != i)
                {
                    long temp = copia[i];
                    copia[i] = copia[min];
                    copia[min] = temp;
                }
            }
            sw.Stop();
            lstOrdenada.DataSource = null; lstOrdenada.DataSource = copia;
            lblDuracion.Text = $"Selection Sort: {sw.Elapsed.TotalMilliseconds / 1000:F4} segundos";
        }

        // Merge Sort
        private void btnMergeSort_Click(object sender, EventArgs e)
        {
            if (numeros.Count == 0) { MessageBox.Show("Genera los datos primero."); return; }
            var copia = new List<long>(numeros);
            var sw = Stopwatch.StartNew();
            MergeSort(copia, 0, copia.Count - 1);
            sw.Stop();
            lstOrdenada.DataSource = null; lstOrdenada.DataSource = copia;
            lblDuracion.Text = $"Merge Sort: {sw.Elapsed.TotalMilliseconds / 1000:F4} segundos";
        }
        private void MergeSort(List<long> arr, int l, int r)
        {
            if (l < r)
            {
                int m = l + (r - l) / 2;
                MergeSort(arr, l, m);
                MergeSort(arr, m + 1, r);
                Merge(arr, l, m, r);
            }
        }
        private void Merge(List<long> arr, int l, int m, int r)
        {
            int n1 = m - l + 1, n2 = r - m;
            long[] L = new long[n1], R = new long[n2];
            for (int i = 0; i < n1; i++) L[i] = arr[l + i];
            for (int j = 0; j < n2; j++) R[j] = arr[m + 1 + j];
            int iL = 0, iR = 0, k = l;
            while (iL < n1 && iR < n2) arr[k++] = (L[iL] <= R[iR]) ? L[iL++] : R[iR++];
            while (iL < n1) arr[k++] = L[iL++];
            while (iR < n2) arr[k++] = R[iR++];
        }

        // Jump Search -
        private void btnJumpSearch_Click(object sender, EventArgs e)
        {
            if (lstOrdenada.DataSource == null) { MessageBox.Show("Ordena los datos primero."); return; }
            if (!long.TryParse(txtBuscar.Text, out long x)) { MessageBox.Show("Ingresa un valor a buscar."); return; }
            var datos = lstOrdenada.Items.Cast<long>().ToList();
            var sw = Stopwatch.StartNew();
            int idx = JumpSearch(datos, x);
            sw.Stop();
            lblDuracion.Text = $"Jump Search: {sw.Elapsed.TotalMilliseconds / 1000:F4} segundos";
            MessageBox.Show(idx >= 0 ? $"Encontrado en posición {idx}" : "No encontrado");
        }

        // Búsqueda Interpolada
        private void btnInterpolatedSearch_Click(object sender, EventArgs e)
        {
            if (lstOrdenada.DataSource == null) { MessageBox.Show("Ordena los datos primero."); return; }
            if (!long.TryParse(txtBuscar.Text, out long x)) { MessageBox.Show("Ingresa un valor a buscar."); return; }
            var datos = lstOrdenada.Items.Cast<long>().ToList();
            var sw = Stopwatch.StartNew();
            int idx = InterpolatedSearch(datos, x);
            sw.Stop();
            lblDuracion.Text = $"Interpolada: {sw.Elapsed.TotalMilliseconds / 1000:F4} segundos";
            MessageBox.Show(idx >= 0 ? $"Encontrado en posición {idx}" : "No encontrado");
        }

        // Búsqueda Binaria
        private void btnBusquedaBinaria_Click(object sender, EventArgs e)
        {
            if (lstOrdenada.DataSource == null) { MessageBox.Show("Ordena los datos primero."); return; }
            if (!long.TryParse(txtBuscar.Text, out long x)) { MessageBox.Show("Ingresa un valor a buscar."); return; }
            var datos = lstOrdenada.Items.Cast<long>().ToList();
            var sw = Stopwatch.StartNew();
            int idx = BusquedaBinaria(datos, x);
            sw.Stop();
            lblDuracion.Text = $"Búsqueda Binaria: {sw.Elapsed.TotalMilliseconds / 1000:F4} segundos";
            MessageBox.Show(idx >= 0 ? $"Encontrado en posición {idx}" : "No encontrado");
        }

        private int JumpSearch(List<long> arr, long x)
        {
            int n = arr.Count, step = (int)Math.Sqrt(n), prev = 0;
            while (prev < n && arr[Math.Min(step, n) - 1] < x)
            { prev = step; step += (int)Math.Sqrt(n); if (prev >= n) return -1; }
            for (int i = prev; i < Math.Min(step, n); i++) if (arr[i] == x) return i;
            return -1;
        }

        private int InterpolatedSearch(List<long> arr, long x)
        {
            int lo = 0, hi = arr.Count - 1;
            while (lo <= hi && x >= arr[lo] && x <= arr[hi])
            {
                if (lo == hi) return arr[lo] == x ? lo : -1;
                long denom = arr[hi] - arr[lo];
                if (denom == 0) break;
                int pos = lo + (int)((hi - lo) * (x - arr[lo]) / (double)denom);
                if (pos < lo || pos > hi) break;
                if (arr[pos] == x) return pos;
                if (arr[pos] < x) lo = pos + 1; else hi = pos - 1;
            }
            return -1;
        }

        private int BusquedaBinaria(List<long> arr, long x)
        {
            int izq = 0, der = arr.Count - 1;
            while (izq <= der)
            {
                int mid = izq + (der - izq) / 2;
                if (arr[mid] == x) return mid;
                if (arr[mid] < x) izq = mid + 1;
                else der = mid - 1;
            }
            return -1;
        }

        private void lstOrdenada_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lblTiempofin_Click(object sender, EventArgs e)
        {

        }
    }
}
