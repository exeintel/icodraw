using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

namespace icodraw;

public class PaintForm : Form
{
    private Bitmap canvas = null!;
    private Color currentColor = Color.Black;
    private int penSize = 4;
    private Point? lastPoint;
    private bool isDrawing;
    private PictureBox pictureBox = null!;
    private Panel colorPreview = null!;

    public PaintForm()
    {
        Text = "Full Paint - Square Canvas";
        ClientSize = new Size(850, 750);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(240, 240, 240);

        int canvasSize = 600;
        canvas = new Bitmap(canvasSize, canvasSize);
        using Graphics g = Graphics.FromImage(canvas);
        g.Clear(Color.White);

        int xOffset = (ClientSize.Width - canvasSize) / 2;

        pictureBox = new PictureBox
        {
            Location = new Point(xOffset, 10),
            Size = new Size(canvasSize, canvasSize),
            Image = canvas,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White
        };
        pictureBox.MouseDown += PictureBox_MouseDown;
        pictureBox.MouseMove += PictureBox_MouseMove;
        pictureBox.MouseUp += PictureBox_MouseUp;
        pictureBox.MouseLeave += (s, e) => { isDrawing = false; lastPoint = null; };

        int controlsY = pictureBox.Bottom + 15;

        colorPreview = new Panel
        {
            Location = new Point(10, controlsY),
            Size = new Size(30, 30),
            BackColor = currentColor,
            BorderStyle = BorderStyle.FixedSingle
        };

        Button colorBtn = new Button
        {
            Text = "Pick Color",
            Location = new Point(50, controlsY),
            Size = new Size(90, 30)
        };
        colorBtn.Click += (s, e) =>
        {
            using ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                currentColor = cd.Color;
                colorPreview.BackColor = currentColor;
            }
        };

        Label penLabel = new Label
        {
            Text = "Pen size:",
            Location = new Point(150, controlsY + 5),
            Size = new Size(60, 20)
        };

        NumericUpDown penSizeNud = new NumericUpDown
        {
            Location = new Point(210, controlsY),
            Size = new Size(60, 24),
            Minimum = 1,
            Maximum = 50,
            Value = penSize
        };
        penSizeNud.ValueChanged += (s, e) => penSize = (int)penSizeNud.Value;

        Button saveBtn = new Button
        {
            Text = "Save PNG",
            Location = new Point(290, controlsY),
            Size = new Size(90, 30)
        };
        saveBtn.Click += SaveButton_Click;

        Button clearBtn = new Button
        {
            Text = "Clear",
            Location = new Point(390, controlsY),
            Size = new Size(90, 30)
        };
        clearBtn.Click += (s, e) =>
        {
            using Graphics g = Graphics.FromImage(canvas);
            g.Clear(Color.White);
            pictureBox.Invalidate();
        };

        Label info = new Label
        {
            Text = "Left-click: paint  |  Right-click: erase",
            Location = new Point(490, controlsY + 5),
            Size = new Size(350, 20),
            ForeColor = Color.Gray
        };

        Controls.AddRange(new Control[] { pictureBox, colorPreview, colorBtn, penLabel, penSizeNud, saveBtn, clearBtn, info });
    }

    private void PictureBox_MouseDown(object? sender, MouseEventArgs e)
    {
        isDrawing = true;
        lastPoint = e.Location;
    }

    private void PictureBox_MouseMove(object? sender, MouseEventArgs e)
    {
        if (!isDrawing || lastPoint == null) return;

        using Graphics g = Graphics.FromImage(canvas);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Color drawColor = e.Button == MouseButtons.Left ? currentColor : Color.White;
        using Pen pen = new Pen(drawColor, penSize)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };

        g.DrawLine(pen, lastPoint.Value, e.Location);
        lastPoint = e.Location;
        pictureBox.Invalidate();
    }

    private void PictureBox_MouseUp(object? sender, MouseEventArgs e)
    {
        isDrawing = false;
        lastPoint = null;
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        using SaveFileDialog sfd = new SaveFileDialog
        {
            Filter = "PNG Image|*.png",
            FileName = "painting.png"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            canvas.Save(sfd.FileName, ImageFormat.Png);
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        canvas?.Dispose();
        base.OnFormClosed(e);
    }
}
