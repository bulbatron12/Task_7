using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Task7
{
    public partial class Form1 : Form
    {
        private readonly FlowLayoutPanel grid;
        private readonly TextBox txtSearch;
        private readonly ComboBox cmbType;
        private readonly CheckBox chkActual;
        private readonly ComboBox cmbSort;
        private readonly Label lblCount;
        private readonly Label lblTotal;

        public Form1()
        {
            Text = "Туристическое агентство «Путешествуй по России» — Список туров";
            Size = new Size(1240, 820);
            MinimumSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);

            // ---------- Верхняя панель управления ----------
            var toolBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = Color.White,
                Padding = new Padding(14)
            };

            // Строка 1: поиск
            var row1 = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight };
            var lblSearch = new Label
            {
                Text = "Поиск по названию и описанию:",
                AutoSize = true,
                Margin = new Padding(0, 6, 8, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            txtSearch = new TextBox { Width = 340, Margin = new Padding(0, 0, 16, 0) };
            txtSearch.TextChanged += (_, _) => RefreshTiles();
            row1.Controls.AddRange(new Control[] { lblSearch, txtSearch });

            // Строка 2: фильтр по типу, галочка, сортировка
            var row2 = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                Margin = new Padding(0, 8, 0, 0)
            };
            var lblType = new Label
            {
                Text = "Тип тура:",
                AutoSize = true,
                Margin = new Padding(0, 6, 8, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            cmbType = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 280, Margin = new Padding(0, 0, 16, 0) };
            cmbType.SelectedIndexChanged += (_, _) => RefreshTiles();

            chkActual = new CheckBox
            {
                Text = "Только актуальные туры",
                AutoSize = true,
                Margin = new Padding(20, 6, 16, 0)
            };
            chkActual.CheckedChanged += (_, _) => RefreshTiles();

            var lblSort = new Label
            {
                Text = "Сортировка по стоимости:",
                AutoSize = true,
                Margin = new Padding(20, 6, 8, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            cmbSort = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 240, Margin = new Padding(0, 0, 0, 0) };
            cmbSort.Items.AddRange(new object[] { "Без сортировки", "По возрастанию цены", "По убыванию цены" });
            cmbSort.SelectedIndex = 0;
            cmbSort.SelectedIndexChanged += (_, _) => RefreshTiles();

            row2.Controls.AddRange(new Control[] { lblType, cmbType, chkActual, lblSort, cmbSort });
            toolBar.Controls.Add(row1);
            toolBar.Controls.Add(row2);

            // ---------- Статистика (правая верхняя часть) ----------
            var stats = new Panel
            {
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = Color.FromArgb(235, 240, 247),
                Padding = new Padding(14, 6, 14, 6)
            };
            var statsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            lblCount = new Label
            {
                Text = "Туров: 0",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(11, 61, 145)
            };
            lblTotal = new Label
            {
                Text = "Общая стоимость: 0 РУБ",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(11, 61, 145)
            };
            statsLayout.Controls.Add(lblCount, 0, 0);
            statsLayout.Controls.Add(lblTotal, 1, 0);
            stats.Controls.Add(statsLayout);

            // ---------- Плитка туров ----------
            grid = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(14),
                BackColor = Color.FromArgb(245, 247, 250)
            };

            Controls.Add(grid);
            Controls.Add(stats);
            Controls.Add(toolBar);

            Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            TourData.Load();

            cmbType.Items.Add("Все типы");
            foreach (var t in TourData.AllTypes)
                cmbType.Items.Add(t);
            cmbType.SelectedIndex = 0;

            RefreshTiles();
        }

        private void RefreshTiles()
        {
            string q = txtSearch.Text.Trim().ToLowerInvariant();
            string? type = cmbType.SelectedIndex == 0 ? null : cmbType.SelectedItem?.ToString();
            bool onlyActual = chkActual.Checked;

            var list = TourData.All
                .Where(t =>
                {
                    bool matchSearch = string.IsNullOrEmpty(q) ||
                                       t.DescriptionForSearch.ToLowerInvariant().Contains(q);
                    bool matchType = type == null || t.Types.Contains(type);
                    bool matchActual = !onlyActual || t.IsActual;
                    return matchSearch && matchType && matchActual;
                })
                .ToList();

            switch (cmbSort.SelectedIndex)
            {
                case 1: list = list.OrderBy(t => t.Price).ToList(); break;
                case 2: list = list.OrderByDescending(t => t.Price).ToList(); break;
            }

            grid.Controls.Clear();

            foreach (var tour in list)
                grid.Controls.Add(CreateTile(tour));

            decimal total = list.Sum(t => t.Price * t.TicketCount);
            lblCount.Text = $"Туров: {list.Count}";
            lblTotal.Text = $"Общая стоимость: {total:N0} РУБ";
        }

        private Panel CreateTile(Tour tour)
        {
            var tile = new Panel
            {
                Size = new Size(260, 370),
                Margin = new Padding(10),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var img = new PictureBox
            {
                Size = new Size(256, 150),
                Location = new Point(2, 2),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(238, 242, 247)
            };

            // Ищем фото тура; если нет — показываем picture.png
            string? photoPath = null;
            if (!string.IsNullOrEmpty(tour.ImagePath))
            {
                var candidate = Path.Combine(AppContext.BaseDirectory, "Туры фото", Path.GetFileName(tour.ImagePath));
                if (File.Exists(candidate))
                    photoPath = candidate;
            }
            photoPath ??= Path.Combine(AppContext.BaseDirectory, "picture.png");

            try { img.Image = Image.FromFile(photoPath); } catch { img.Image = null; }

            var lblName = new Label
            {
                Text = tour.Name,
                Location = new Point(8, 156),
                Size = new Size(244, 44),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                AutoEllipsis = true
            };

            var lblCountry = new Label
            {
                Text = $"{tour.CountryName} ({tour.CountryCode})",
                Location = new Point(8, 200),
                Size = new Size(244, 18),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(100, 116, 139)
            };

            var lblPrice = new Label
            {
                Text = tour.PriceText,
                Location = new Point(8, 222),
                Size = new Size(120, 22),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(11, 61, 145)
            };

            var lblTickets = new Label
            {
                Text = tour.TicketText,
                Location = new Point(140, 226),
                Size = new Size(112, 18),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(100, 116, 139)
            };

            var lblStatus = new Label
            {
                Text = tour.StatusText,
                Location = new Point(8, 250),
                Size = new Size(244, 18),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = tour.IsActual ? Color.FromArgb(22, 163, 74) : Color.FromArgb(220, 38, 38)
            };

            tile.Controls.AddRange(new Control[] { img, lblName, lblCountry, lblPrice, lblTickets, lblStatus });
            return tile;
        }
    }
}
