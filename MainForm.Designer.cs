using System;
using System.Drawing;
using System.Windows.Forms;

namespace TextEditor
{
    // Acesta este formularul individual de document
    public class ChildForm : Form
    {
        private RichTextBox richTextBox;
        private ContextMenuStrip contextMenuEditor;
        private static int counter = 1; // Pentru a numerota documentele (Doc 1, Doc 2...)

        public ChildForm()
        {
            this.Text = "Document " + counter++;
            this.Size = new Size(400, 300);

            // Permitem formularului să fie redimensionat în interiorul părintelui
            this.WindowState = FormWindowState.Normal;

            InitializeEditorComponents();
        }

        private void InitializeEditorComponents()
        {
            // 1. Inițializare RichTextBox (zona de editare)
            richTextBox = new RichTextBox();
            richTextBox.Dock = DockStyle.Fill; // Umple tot formularul
            richTextBox.Font = new Font("Consolas", 12);

            // 2. Inițializare ContextMenuStrip (Meniu click-dreapta)
            contextMenuEditor = new ContextMenuStrip();

            // Adăugare opțiuni: Tăiere, Copiere, Lipire
            ToolStripMenuItem itemCut = new ToolStripMenuItem("Tăiere", null, new EventHandler(Action_Cut));
            ToolStripMenuItem itemCopy = new ToolStripMenuItem("Copiere", null, new EventHandler(Action_Copy));
            ToolStripMenuItem itemPaste = new ToolStripMenuItem("Lipire", null, new EventHandler(Action_Paste));

            // Adăugăm iconițe standard (opțional, folosim resurse de sistem dacă există, aici doar text)
            itemCut.ShortcutKeys = Keys.Control | Keys.X;
            itemCopy.ShortcutKeys = Keys.Control | Keys.C;
            itemPaste.ShortcutKeys = Keys.Control | Keys.V;

            contextMenuEditor.Items.Add(itemCut);
            contextMenuEditor.Items.Add(itemCopy);
            contextMenuEditor.Items.Add(itemPaste);

            // 3. Asocierea meniului contextual cu RichTextBox
            richTextBox.ContextMenuStrip = contextMenuEditor;

            // Adăugarea controlului în formular
            this.Controls.Add(richTextBox);
        }

        // Logică pentru Tăiere
        private void Action_Cut(object sender, EventArgs e)
        {
            if (richTextBox.SelectedText != "")
                richTextBox.Cut();
        }

        // Logică pentru Copiere
        private void Action_Copy(object sender, EventArgs e)
        {
            if (richTextBox.SelectedText != "")
                richTextBox.Copy();
        }

        // Logică pentru Lipire
        private void Action_Paste(object sender, EventArgs e)
        {
            if (Clipboard.ContainsText())
                richTextBox.Paste();
        }
    }
}