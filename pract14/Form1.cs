using System.Web;

namespace PRACT14
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            try
            {
                string text = textBox1.Text.Trim();

                if (text == string.Empty)
                {
                    MessageBox.Show("введите выражение");
                    return;
                }

                File.WriteAllText("t.txt", text);

                Stack<char> stack = new Stack<char>();

                bool error = false;
                int errorPos = -1;

                for (int i = 0; i < text.Length; i++)
                {
                    if (text[i] == '(')
                    {
                        stack.Push('(');
                    }
                    if (text[i] == ')')
                    {
                        if (stack.Count == 0)
                        {
                            error = true;
                            errorPos = i + 1;
                            break;
                        }
                        stack.Pop();
                    }
                }
                textBox2.Clear();

                string newtext = text;

                if (!error && stack.Count == 0)
                {
                    textBox2.Text = "—кобки сбалансированы ";
                    File.WriteAllText("t1.txt", text);
                    return;
                }
                textBox2.AppendText("ќшибка, скобки не сбалансированы" + ".");
                if (error)
                {
                    textBox2.AppendText(" Ћишн€€ скобка в позиции: " + errorPos + ".");
                    newtext = newtext.Remove(errorPos - 1, 1);
                }
                while (stack.Count > 0)
                {
                    newtext += ")";
                    stack.Pop();
                }
                File.WriteAllText("t1.txt", newtext);

                textBox2.AppendText(" »справленное выражение: ");
                textBox2.AppendText(newtext);
            }
            catch
            {
                MessageBox.Show("ошибка при работе с файлом");
            }
        }
    }
}