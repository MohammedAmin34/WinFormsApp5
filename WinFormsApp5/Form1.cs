namespace WinFormsApp5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            button1.Click += Button1_Click;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Button1_Click(object? sender, EventArgs e)
        {

            var answers = new System.Collections.Generic.Dictionary<CheckedListBox, int[]>()
            {
                { checkedListBox1, new[] { 0 } },
                { checkedListBox2, new[] { 0 } },
                { checkedListBox3, new[] { 0 } },
                { checkedListBox5, new[] { 0, 3 } },
                { checkedListBox6, new[] { 0, 2 } },
                { checkedListBox7, new[] { 1 } },
                { checkedListBox8, new[] { 0 } },
            };

            int correctCount = 0;
            int total = answers.Count;

            foreach (var kvp in answers)
            {
                var control = kvp.Key;
                var expected = kvp.Value;


                var selected = new System.Collections.Generic.HashSet<int>();
                foreach (int i in control.CheckedIndices)
                    selected.Add(i);


                bool isCorrect = selected.Count == expected.Length;
                if (isCorrect)
                {
                    foreach (var idx in expected)
                    {
                        if (!selected.Contains(idx))
                        {
                            isCorrect = false;
                            break;
                        }
                    }
                }

                if (isCorrect) correctCount++;


                control.BackColor = isCorrect ? Color.LightGreen : Color.LightPink;


                for (int i = 0; i < control.Items.Count; i++)
                    control.SetItemChecked(i, false);

                foreach (var idx in expected)
                {
                    if (idx >= 0 && idx < control.Items.Count)
                        control.SetItemChecked(idx, true);
                }


                control.Enabled = false;
            }

            MessageBox.Show($"Du fick {correctCount} av {total} rätt.", "Resultat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
