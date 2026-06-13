using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Бухгалтерия.Helpers;

namespace Бухгалтерия
{
    public partial class PuzzleCaptchaForm : Form
    {
        private const int PieceCount = 4;
        private const int PieceSize = 160;

        private readonly Panel[] _slots = new Panel[PieceCount];
        private readonly PictureBox[] _pieces = new PictureBox[PieceCount];
        private readonly Panel _slotsPanel;
        private readonly Panel _piecesPanel;
        private Bitmap _sourceImage;

        public PuzzleCaptchaForm()
        {
            InitializeComponent();
            FormBackgroundHelper.Apply(this);

            _slotsPanel = new Panel
            {
                Location = new Point(95, 110),
                Size = new Size(PieceSize * 2 + 10, PieceSize * 2 + 10),
                BackColor = Color.Transparent
            };

            _piecesPanel = new Panel
            {
                Location = new Point(495, 110),
                Size = new Size(PieceSize * 2 + 10, PieceSize * 2 + 10),
                BackColor = Color.Transparent
            };

            Controls.Add(_slotsPanel);
            Controls.Add(_piecesPanel);
            _slotsPanel.BringToFront();
            _piecesPanel.BringToFront();

            CreateSlots();
            LoadPuzzle();
        }

        private void CreateSlots()
        {
            _slotsPanel.Controls.Clear();

            for (int i = 0; i < PieceCount; i++)
            {
                int row = i / 2;
                int col = i % 2;

                var slot = new Panel
                {
                    Tag = i,
                    Location = new Point(col * (PieceSize + 10), row * (PieceSize + 10)),
                    Size = new Size(PieceSize, PieceSize),
                    BackColor = Color.FromArgb(180, 200, 200, 200),
                    BorderStyle = BorderStyle.FixedSingle,
                    AllowDrop = true
                };

                slot.DragEnter += Slot_DragEnter;
                slot.DragDrop += Slot_DragDrop;
                _slots[i] = slot;
                _slotsPanel.Controls.Add(slot);
            }
        }

        private void LoadPuzzle()
        {
            DisposePieces();
            _sourceImage = LoadCaptchaImage();
            if (_sourceImage == null)
                return;

            _piecesPanel.Controls.Clear();
            var indices = Enumerable.Range(0, PieceCount).OrderBy(_ => Guid.NewGuid()).ToArray();

            for (int displayIndex = 0; displayIndex < PieceCount; displayIndex++)
            {
                int pieceIndex = indices[displayIndex];
                int row = pieceIndex / 2;
                int col = pieceIndex % 2;

                int pieceWidth = _sourceImage.Width / 2;
                int pieceHeight = _sourceImage.Height / 2;

                var pieceBitmap = new Bitmap(pieceWidth, pieceHeight);
                using (Graphics g = Graphics.FromImage(pieceBitmap))
                {
                    g.DrawImage(_sourceImage,
                        new Rectangle(0, 0, pieceWidth, pieceHeight),
                        new Rectangle(col * pieceWidth, row * pieceHeight, pieceWidth, pieceHeight),
                        GraphicsUnit.Pixel);
                }

                int displayRow = displayIndex / 2;
                int displayCol = displayIndex % 2;

                var piece = new PictureBox
                {
                    Image = pieceBitmap,
                    Tag = pieceIndex,
                    Size = new Size(PieceSize, PieceSize),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Location = new Point(displayCol * (PieceSize + 10), displayRow * (PieceSize + 10)),
                    Cursor = Cursors.Hand,
                    BackColor = Color.White
                };

                piece.MouseDown += Piece_MouseDown;
                _pieces[displayIndex] = piece;
                _piecesPanel.Controls.Add(piece);
            }

            btnOk.Enabled = false;
        }

        private static Bitmap LoadCaptchaImage()
        {
            string baseDir = Application.StartupPath;
            string projectDir = Path.GetFullPath(Path.Combine(Application.StartupPath, "..", ".."));

            string[] searchDirs = { baseDir, projectDir };
            string[] extensions = { ".png", ".jpg", ".jpeg", ".bmp" };
            string[] names = { "captcha", "photo" };

            foreach (string dir in searchDirs.Distinct())
            {
                foreach (string name in names)
                {
                    foreach (string ext in extensions)
                    {
                        string fullPath = Path.Combine(dir, name + ext);
                        if (!File.Exists(fullPath))
                            continue;

                        Bitmap loaded = TryLoadBitmap(fullPath);
                        if (loaded != null)
                            return PrepareSquareImage(loaded);
                    }
                }
            }

            MessageBox.Show(
                "Не найдено изображение captcha.png в папке приложения.\n" +
                "Положите ваше фото (PNG или JPG) в папку проекта с именем captcha.png.",
                "Капча", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }

        private static Bitmap TryLoadBitmap(string fullPath)
        {
            try
            {
                using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var temp = new Bitmap(stream))
                {
                    return new Bitmap(temp);
                }
            }
            catch
            {
                return null;
            }
        }

        private static Bitmap PrepareSquareImage(Bitmap source)
        {
            int size = Math.Min(source.Width, source.Height);
            int x = (source.Width - size) / 2;
            int y = (source.Height - size) / 2;

            var square = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(square))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(source,
                    new Rectangle(0, 0, size, size),
                    new Rectangle(x, y, size, size),
                    GraphicsUnit.Pixel);
            }

            if (!ReferenceEquals(source, square))
                source.Dispose();

            return square;
        }

        private void Piece_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            var piece = (PictureBox)sender;
            piece.DoDragDrop(piece, DragDropEffects.Move);
            CheckCompletion();
        }

        private void Slot_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(PictureBox)))
                e.Effect = DragDropEffects.Move;
        }

        private void Slot_DragDrop(object sender, DragEventArgs e)
        {
            var piece = e.Data.GetData(typeof(PictureBox)) as PictureBox;
            var slot = (Panel)sender;

            if (piece == null || slot == null)
                return;

            if (slot.Controls.Count > 0)
                return;

            RemovePieceFromSlot(piece);
            piece.Location = new Point(0, 0);
            piece.Size = slot.ClientSize;
            slot.Controls.Add(piece);
            CheckCompletion();
        }

        private void RemovePieceFromSlot(PictureBox piece)
        {
            foreach (Panel slot in _slots)
            {
                if (slot.Controls.Contains(piece))
                    slot.Controls.Remove(piece);
            }

            if (_piecesPanel.Controls.Contains(piece))
                return;

            int freeIndex = _piecesPanel.Controls.Count;
            int row = freeIndex / 2;
            int col = freeIndex % 2;
            piece.Size = new Size(PieceSize, PieceSize);
            piece.Location = new Point(col * (PieceSize + 10), row * (PieceSize + 10));
            _piecesPanel.Controls.Add(piece);
        }

        private void CheckCompletion()
        {
            bool complete = true;

            for (int i = 0; i < PieceCount; i++)
            {
                if (_slots[i].Controls.Count != 1)
                {
                    complete = false;
                    break;
                }

                var piece = _slots[i].Controls[0] as PictureBox;
                if (piece == null || (int)piece.Tag != i)
                {
                    complete = false;
                    break;
                }
            }

            btnOk.Enabled = complete;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            foreach (Panel slot in _slots)
                slot.Controls.Clear();

            LoadPuzzle();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (btnOk.Enabled)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void DisposePieces()
        {
            foreach (PictureBox piece in _pieces.Where(p => p != null))
            {
                if (piece.Image != null)
                {
                    piece.Image.Dispose();
                    piece.Image = null;
                }
            }

            _sourceImage?.Dispose();
            _sourceImage = null;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            DisposePieces();
            base.OnFormClosed(e);
        }
    }
}
