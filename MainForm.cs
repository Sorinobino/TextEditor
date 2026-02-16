using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Mdi
{
    // Punctul de intrare in aplicatie
    static class Program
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
        // Controale UI
        private TextBox textBox;
        private MenuStrip menuStrip;
        private ContextMenuStrip contextMenu;

        // Gestiune stare fisier
        private string caleaFisierCurent = null;
        private bool esteModificat = false;

        public MainForm()
        {
            InitializareComponente();
            AplicaIconiteSistem();
            ActualizeazaTitlu();
        }

        private void InitializareComponente()
        {
            // Setari de baza ale ferestrei
            this.Text = "Editor Text";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // --- 1. MENUSTRIP (Meniul Principal) ---
            menuStrip = new MenuStrip();

            // Meniu Fisier
            ToolStripMenuItem menuFisier = new ToolStripMenuItem("&Fisier");

            var itemNou = new ToolStripMenuItem("&Nou", null, (s, e) => ActiuneNou(), Keys.Control | Keys.N);
            var itemDeschide = new ToolStripMenuItem("&Deschidere...", null, (s, e) => ActiuneDeschide(), Keys.Control | Keys.O);
            var itemSalveaza = new ToolStripMenuItem("&Salvare", null, (s, e) => ActiuneSalveaza(), Keys.Control | Keys.S);
            var itemSalveazaCa = new ToolStripMenuItem("Salvare &ca...", null, (s, e) => ActiuneSalveazaCa());
            var itemIesire = new ToolStripMenuItem("&Iesire", null, (s, e) => this.Close(), Keys.Alt | Keys.F4);

            menuFisier.DropDownItems.AddRange(new ToolStripItem[] {
                itemNou, itemDeschide, itemSalveaza, itemSalveazaCa, new ToolStripSeparator(), itemIesire
            });

            // Meniu Editare
            ToolStripMenuItem menuEditare = new ToolStripMenuItem("&Editare");
            var itemAnulare = new ToolStripMenuItem("&Anulare", null, (s, e) => textBox.Undo(), Keys.Control | Keys.Z);
            var itemTaiere = new ToolStripMenuItem("&Taiere", null, (s, e) => textBox.Cut(), Keys.Control | Keys.X);
            var itemCopiere = new ToolStripMenuItem("&Copiere", null, (s, e) => textBox.Copy(), Keys.Control | Keys.C);
            var itemLipire = new ToolStripMenuItem("&Lipire", null, (s, e) => textBox.Paste(), Keys.Control | Keys.V);

            menuEditare.DropDownItems.AddRange(new ToolStripItem[] {
                itemAnulare, new ToolStripSeparator(), itemTaiere, itemCopiere, itemLipire
            });

            menuStrip.Items.AddRange(new ToolStripItem[] { menuFisier, menuEditare });

            // --- 2. CONTEXTMENUSTRIP (Meniu Click Dreapta) ---
            contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Anulare", null, (s, e) => textBox.Undo());
            contextMenu.Items.Add(new ToolStripSeparator());
            contextMenu.Items.Add("Taiere", null, (s, e) => textBox.Cut());
            contextMenu.Items.Add("Copiere", null, (s, e) => textBox.Copy());
            contextMenu.Items.Add("Lipire", null, (s, e) => textBox.Paste());

            // --- 3. TEXTBOX (Zona de editare) ---
            textBox = new TextBox
            {
                Multiline = true,
                Dock = DockStyle.Fill,
                ScrollBars = ScrollBars.Both,
                Font = new Font("Consolas", 12f),
                BorderStyle = BorderStyle.None,
                AcceptsTab = true,
                ContextMenuStrip = contextMenu // Asociere meniu contextual
            };

            // Detectarea schimbarilor in text
            textBox.TextChanged += (s, e) => {
                if (!esteModificat)
                {
                    esteModificat = true;
                    ActualizeazaTitlu();
                }
            };

            // Adaugare pe forma
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(textBox);
            this.Controls.Add(menuStrip);

            // Gestionare inchidere fereastra
            this.FormClosing += MainForm_FormClosing;
        }

        private void AplicaIconiteSistem()
        {
            try
            {
                // Iconita aplicatiei (bara de titlu)
                this.Icon = SystemIcons.Application;

                // Extragere iconite din sistem pentru elementele de meniu
                // Convertim Icon in Bitmap pentru ToolStripMenuItem.Image

                // Meniu Fisier
                menuStrip.Items[0].Image = SystemIcons.WinLogo.ToBitmap(); // Fisier
                ((ToolStripMenuItem)menuStrip.Items[0]).DropDownItems[0].Image = SystemIcons.Application.ToBitmap(); // Nou
                ((ToolStripMenuItem)menuStrip.Items[0]).DropDownItems[1].Image = SystemIcons.WinLogo.ToBitmap();    // Deschidere
                ((ToolStripMenuItem)menuStrip.Items[0]).DropDownItems[2].Image = SystemIcons.Information.ToBitmap(); // Salvare

                // Meniu Editare
                menuStrip.Items[1].Image = SystemIcons.Shield.ToBitmap(); // Editare
                ((ToolStripMenuItem)menuStrip.Items[1]).DropDownItems[2].Image = SystemIcons.Question.ToBitmap(); // Taiere
                ((ToolStripMenuItem)menuStrip.Items[1]).DropDownItems[3].Image = SystemIcons.Asterisk.ToBitmap(); // Copiere
                ((ToolStripMenuItem)menuStrip.Items[1]).DropDownItems[4].Image = SystemIcons.Shield.ToBitmap();   // Lipire

                // Meniu Contextual
                contextMenu.Items[0].Image = SystemIcons.Warning.ToBitmap(); // Anulare
                contextMenu.Items[2].Image = SystemIcons.Question.ToBitmap(); // Taiere
                contextMenu.Items[3].Image = SystemIcons.Asterisk.ToBitmap(); // Copiere
                contextMenu.Items[4].Image = SystemIcons.Shield.ToBitmap();   // Lipire
            }
            catch { /* Continuam fara iconite daca apare o eroare de sistem */ }
        }

        private void ActualizeazaTitlu()
        {
            string numeFisier = caleaFisierCurent != null ? Path.GetFileName(caleaFisierCurent) : "Fara titlu";
            string prefix = esteModificat ? "*" : "";
            this.Text = $"{prefix}{numeFisier} - Editor Text";
        }

        // --- LOGICA DE GESTIUNE FISIERE ---

        private void ActiuneNou()
        {
            if (VerificaSiSalveaza())
            {
                textBox.Clear();
                caleaFisierCurent = null;
                esteModificat = false;
                ActualizeazaTitlu();
            }
        }

        private void ActiuneDeschide()
        {
            if (VerificaSiSalveaza())
            {
                using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Fisiere text (*.txt)|*.txt|Toate fisierele (*.*)|*.*" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        textBox.Text = File.ReadAllText(ofd.FileName);
                        caleaFisierCurent = ofd.FileName;
                        esteModificat = false;
                        ActualizeazaTitlu();
                    }
                }
            }
        }

        private bool ActiuneSalveaza()
        {
            if (caleaFisierCurent == null) return ActiuneSalveazaCa();

            try
            {
                File.WriteAllText(caleaFisierCurent, textBox.Text);
                esteModificat = false;
                ActualizeazaTitlu();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la salvare: " + ex.Message);
                return false;
            }
        }

        private bool ActiuneSalveazaCa()
        {
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Fisiere text (*.txt)|*.txt|Toate fisierele (*.*)|*.*" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    caleaFisierCurent = sfd.FileName;
                    return ActiuneSalveaza();
                }
            }
            return false;
        }

        private bool VerificaSiSalveaza()
        {
            if (!esteModificat) return true;

            var rezultat = MessageBox.Show(
                "Doriti sa salvati modificarile?",
                "Editor Text",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (rezultat == DialogResult.Yes) return ActiuneSalveaza();
            if (rezultat == DialogResult.No) return true;

            return false; // Utilizatorul a dat Cancel
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!VerificaSiSalveaza()) e.Cancel = true;
        }
    }
}