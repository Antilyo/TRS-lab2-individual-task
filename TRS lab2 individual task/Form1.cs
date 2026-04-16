using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TRS_lab2_individual_task
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string directory = @"C:\Users\User\4 курс\Теорія розподілених систем\Individual task lab2";

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox1.Items.Add("Процеси запущено");
            int fileCounter = 1;
            try
            {
                // paint
                for (int i = 0; i < 3; i++)
                {
                    StartProcess("mspaint", $"name{fileCounter}.bmp", "mspaint");
                    fileCounter++;
                }
                // блокнот
                for (int i = 0; i < 5; i++)
                {
                    StartProcess("notepad", $"name{fileCounter}.txt", "блокнот");
                    fileCounter++;
                }
                // word
                for (int i = 0; i < 2; i++)
                {
                    StartProcess("winword", $"name{fileCounter}.docx", "winword");
                    fileCounter++;
                }
                // excel
                for (int i = 0; i < 1; i++)
                {
                    StartProcess("excel", $"name{fileCounter}.xlsx", "Excel");
                    fileCounter++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка запуску: " + ex.Message);
            }
        }

        private void StartProcess(string processName, string fileName, string programName)
        {
            string fullPath = Path.Combine(directory, fileName);

            Process newProc = new Process();
            newProc.StartInfo.FileName = processName;
            newProc.StartInfo.Arguments = $"\"{fullPath}\"";
            newProc.EnableRaisingEvents = true;
            newProc.Exited += (sender, e) =>
            {
                Invoke(new Action(() => { listBox1.Items.Add($"Закрито {programName} - файл {fileName} відредагований"); }));
            };
            newProc.Start();
        }
    }
}
