using System.Drawing.Imaging;

namespace icodraw;

public class PixelEditorForm : Form
{
    private readonly int gridSize;
    private readonly Color[,] pixels;
    private Color currentColor = Color.Black;
    private int cellSize;
    private Panel canvasPanel = null!;
    private Panel colorPreview = null!;
    private bool isDrawing;
    private MouseButtons drawingButton;

    public PixelEditorForm(int gridSize)
    {
        this.gridSize = gridSize;
        pixels = new Color[gridSize, gridSize];
        for (int y = 0; y < gridSize; y++)
            for (int x = 0; x < gridSize; x++)
                pixels[x, y] = Color.White;

        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Text = $"Pixel Editor - {gridSize}x{gridSize}";
        ClientSize = new Size(850, 750);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(240, 240, 240);

        int available = Math.Min(ClientSize.Width - 40, ClientSize.Height - 130);
        cellSize = available / gridSize;
        int canvasPixelSize = cellSize * gridSize;

        canvasPanel = new Panel
        {
            Location = new Point((ClientSize.Width - canvasPixelSize) / 2, 10),
            Size = new Size(canvasPixelSize, canvasPixelSize),
            BackColor = Color.WhiteSmoke
        };
        canvasPanel.MouseDown += CanvasPanel_MouseDown;
        canvasPanel.MouseMove += CanvasPanel_MouseMove;
        canvasPanel.MouseUp += CanvasPanel_MouseUp;
        canvasPanel.Paint += CanvasPanel_Paint;

        int controlsY = canvasPanel.Bottom + 15;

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

        Button saveBtn = new Button
        {
            Text = "Save PNG",
            Location = new Point(150, controlsY),
            Size = new Size(90, 30)
        };
        saveBtn.Click += SaveButton_Click;

        Button clearBtn = new Button
        {
            Text = "Clear",
            Location = new Point(250, controlsY),
            Size = new Size(90, 30)
        };
        clearBtn.Click += (s, e) =>
        {
            for (int y = 0; y < gridSize; y++)
                for (int x = 0; x < gridSize; x++)
                    pixels[x, y] = Color.White;
            canvasPanel.Invalidate();
        };

        Label info = new Label
        {
            Text = "Left-click: paint  |  Right-click: erase",
            Location = new Point(350, controlsY + 5),
            Size = new Size(300, 20),
            ForeColor = Color.Gray
        };

        Controls.AddRange(new Control[] { canvasPanel, colorPreview, colorBtn, saveBtn, clearBtn, info });
    }

    private void CanvasPanel_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;

        for (int y = 0; y < gridSize; y++)
        {
            for (int x = 0; x < gridSize; x++)
            {
                using Brush b = new SolidBrush(pixels[x, y]);
                g.FillRectangle(b, x * cellSize, y * cellSize, cellSize, cellSize);
            }
        }

        using Pen gridPen = new Pen(Color.FromArgb(180, 180, 180));
        for (int i = 0; i <= gridSize; i++)
        {
            g.DrawLine(gridPen, i * cellSize, 0, i * cellSize, gridSize * cellSize);
            g.DrawLine(gridPen, 0, i * cellSize, gridSize * cellSize, i * cellSize);
        }
    }

    private void CanvasPanel_MouseDown(object? sender, MouseEventArgs e)
    {
        isDrawing = true;
        drawingButton = e.Button;
        SetPixelFromMouse(e.Location);
    }

    private void CanvasPanel_MouseMove(object? sender, MouseEventArgs e)
    {
        if (isDrawing)
            SetPixelFromMouse(e.Location);
    }

    private void CanvasPanel_MouseUp(object? sender, MouseEventArgs e)
    {
        isDrawing = false;
    }

    private void SetPixelFromMouse(Point location)
    {
        int x = location.X / cellSize;
        int y = location.Y / cellSize;
        if (x >= 0 && x < gridSize && y >= 0 && y < gridSize)
        {
            pixels[x, y] = drawingButton == MouseButtons.Left ? currentColor : Color.White;
            canvasPanel.Invalidate();
        }
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        using SaveFileDialog sfd = new SaveFileDialog
        {
            Filter = "PNG Image|*.png",
            FileName = $"icon_{gridSize}x{gridSize}.png"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            using Bitmap bmp = new Bitmap(gridSize, gridSize);
            for (int y = 0; y < gridSize; y++)
                for (int x = 0; x < gridSize; x++)
                    bmp.SetPixel(x, y, pixels[x, y]);
            bmp.Save(sfd.FileName, ImageFormat.Png);
        }
    }
}
