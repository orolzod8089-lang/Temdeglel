namespace Temdeglel
{
    public partial class Form1 : Form
    {
        int tabNumber = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ///// доод мөрийг гаргах
            statusStrip1.Parent = this;
            statusStrip1.Dock = DockStyle.Bottom;
            statusStrip1.Visible = true;
            statusStrip1.SendToBack();
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.BringToFront();

            ///// табуудыг үүсгэх
            tabControl1.TabPages.Clear();
            NewTab();
            NewTab();
            tabControl1.SelectedIndex = 0;
            tabControl1.SelectedIndexChanged += (s, ev) => ShowPosition();
        }

        // Идэвхтэй табын бичих талбар
        RichTextBox? CurrentBox()
        {
            return tabControl1.SelectedTab?.Controls.OfType<RichTextBox>().FirstOrDefault();
        }

        // Шинэ таб
        void NewTab()
        {
            tabNumber++;
            TabPage page = new TabPage("Тэмдэглэл" + tabNumber);
            RichTextBox box = new RichTextBox();
            box.Dock = DockStyle.Fill;
            box.Font = new Font("Segoe UI", 12);
            box.WordWrap = false;

            box.SelectionChanged += (s, e) => ShowPosition();
            box.TextChanged += (s, e) =>
            {
                if (!page.Text.EndsWith("*")) page.Text += "*";
            };

            page.Controls.Add(box);
            tabControl1.TabPages.Add(page);
            tabControl1.SelectedTab = page;
            box.Focus();
            ShowPosition();
        }

        // Мөр, баганын дугаар
        void ShowPosition()
        {
            RichTextBox? box = CurrentBox();
            if (box == null) return;

            int index = box.SelectionStart;
            int line = box.GetLineFromCharIndex(index);
            int column = index - box.GetFirstCharIndexFromLine(line);
            lblPosition.Text = "Мөр: " + (line + 1) + "  Багана: " + (column + 1);
        }

        // Зураг оруулах
        void InsertImage()
        {
            RichTextBox? box = CurrentBox();
            if (box == null) return;

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Зураг|*.png;*.jpg;*.jpeg;*.bmp;*.gif";
            if (dialog.ShowDialog() != DialogResult.OK) return;

            using (Image image = Image.FromFile(dialog.FileName))
            {
                int width = Math.Min(400, image.Width);
                int height = image.Height * width / image.Width;
                using (Bitmap small = new Bitmap(image, width, height))
                {
                    Clipboard.SetImage(small);
                    box.Paste();
                }
            }
        }

        // Хадгалах
        void SaveNote()
        {
            RichTextBox? box = CurrentBox();
            if (box == null) return;

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Rich Text|*.rtf";
            if (dialog.ShowDialog() != DialogResult.OK) return;

            box.SaveFile(dialog.FileName);
            tabControl1.SelectedTab!.Text = Path.GetFileName(dialog.FileName);
        }

        // Нээх
        void OpenNote()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Rich Text|*.rtf";
            if (dialog.ShowDialog() != DialogResult.OK) return;

            NewTab();
            CurrentBox()!.LoadFile(dialog.FileName);
            tabControl1.SelectedTab!.Text = Path.GetFileName(dialog.FileName);
        }

        private void newToolStripButton_Click(object sender, EventArgs e)
        {
            NewTab();
        }

        private void openToolStripButton_Click(object sender, EventArgs e)
        {
            OpenNote();
        }

        private void saveToolStripButton_Click(object sender, EventArgs e)
        {
            SaveNote();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            InsertImage();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            panelInfo.Visible = false;
        }

        private void btnMyInfo_ButtonClick(object sender, EventArgs e)
        {
            panelInfo.Location = new Point(
                (ClientSize.Width - panelInfo.Width) / 2,
                (ClientSize.Height - panelInfo.Height) / 2);
            panelInfo.Visible = true;
            panelInfo.BringToFront();
        }

        // Designer-т холбогдсон хоосон функцүүд
        private void label1_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void lblPosition_Click(object sender, EventArgs e) { }
        private void helpToolStripButton_Click(object sender, EventArgs e) { }
    }
}