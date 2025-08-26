using System;
using System.Windows.Forms;
using not_defyeri.Data;
using NotDefteri.Models;
using System.ComponentModel;

namespace not_defyeri   // Designer’daki namespace neyse AYNI olmalı
{
    public partial class Form1 : Form
    {
        private JsonNoteRepository _repo;
        private Guid? _selectedId = null;
        public Form1()
        {
            InitializeComponent();   // Designer’ın kurduğu kontrolleri hazırlar
            this.Load += MainForm_Load;

        }
        // Designer'ın beklediği ama henüz yazmadığımız event metodları
        private void button1_Click(object sender, EventArgs e)
        {
            var note = new Note
            {
                Title = txtTitle.Text?.Trim(),
                Content = txtContent.Text?.Trim()
            };

            if (string.IsNullOrWhiteSpace(note.Title))
            {
                MessageBox.Show("Başlık boş olamaz.");
                return;
            }

            _repo.Add(note);
            txtTitle.Clear();
            txtContent.Clear();
            RefreshGrid(txtSearch.Text);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId is null)
            {
                MessageBox.Show("Güncellemek için listeden bir not seç.");
                return;
            }

            var note = _repo.GetById(_selectedId.Value);
            if (note == null) return;

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Başlık boş olamaz.");
                return;
            }

            note.Title = txtTitle.Text.Trim();
            note.Content = txtContent.Text.Trim();
            _repo.Update(note);

            RefreshGrid(txtSearch.Text);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            _repo = new JsonNoteRepository();
            RefreshGrid();
        }
        private void RefreshGrid(string search = null)
        {
            var list = _repo.GetAll();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.ToLower();
                list = list.FindAll(n =>
                    (n.Title != null && n.Title.ToLower().Contains(s)) ||
                    (n.Content != null && n.Content.ToLower().Contains(s)));
            }

            gridNotes.AutoGenerateColumns = true;
            gridNotes.DataSource = null;
            gridNotes.DataSource = list;
        }

        private void gridNotes_SelectionChanged(object sender, EventArgs e)
        {
            if (gridNotes.CurrentRow?.DataBoundItem is Note n)
            {
                _selectedId = n.Id;
                txtTitle.Text = n.Title;
                txtContent.Text = n.Content;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId is null)
            {
                MessageBox.Show("Silmek için listeden bir not seç.");
                return;
            }

            var ok = MessageBox.Show("Seçili not silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (ok == DialogResult.Yes)
            {
                _repo.Delete(_selectedId.Value);
                _selectedId = null;
                txtTitle.Clear();
                txtContent.Clear();
                RefreshGrid(txtSearch.Text);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid(txtSearch.Text);
        }
    }
}
