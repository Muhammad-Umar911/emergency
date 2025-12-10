using System;
using System.IO;
using System.Windows.Forms;

namespace DSA2021G43
{
    internal class FileHandling
    {
        public static void ShowDataToTable(string FilePath, DataGridView dataGridView)
        {
            try
            {
                dataGridView.Rows.Clear();
                dataGridView.Columns.Clear();

                string[] lines = File.ReadAllLines(FilePath);

                if (lines.Length == 0)
                {
                    MessageBox.Show("CSV file is empty.");
                    return;
                }

                string[] headers = lines[0].Split(',');
                foreach (string header in headers)
                {
                    dataGridView.Columns.Add(header, header);
                }

                for (int i = 1; i < lines.Length; i++)
                {
                    string[] cells = lines[i].Split(',');
                    dataGridView.Rows.Add(cells);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error reading file: " + ex.Message);
            }
        }
    }
}
