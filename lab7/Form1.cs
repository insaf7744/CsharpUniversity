using System;
using System.Drawing;
using System.Windows.Forms;

namespace lab7;

public partial class Form1 : Form
{
    private int size = 3;       // размер поля
    private int winLen = 3;     // длина выигрышной комбинации
    private int[,] board = new int[3, 3];
    private int currentPlayer = 1;
    private int scoreP1 = 0, scoreP2 = 0;
    private int[]? winLine = null;
    private bool gameOver = false;

    private const int GRID_X = 20, GRID_Y = 100, GRID_SIZE = 480;

    public Form1()
    {
        InitializeComponent();
    }

    private void radio_CheckedChanged(object sender, EventArgs e)
    {
        if (radio3x3.Checked) { size = 3; winLen = 3; }
        else { size = 10; winLen = 5; }
        NewGame();
    }

    private void buttonReset_Click(object sender, EventArgs e)
    {
        scoreP1 = 0; scoreP2 = 0;
        labelScoreP1.Text = "0";
        labelScoreP2.Text = "0";
        NewGame();
    }

    private void buttonNewGame_Click(object sender, EventArgs e) => NewGame();

    private void NewGame()
    {
        board = new int[size, size];
        currentPlayer = 1;
        winLine = null;
        gameOver = false;
        Invalidate();
    }

    private void Form1_Paint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        float cell = (float)GRID_SIZE / size;

        // Сетка
        Pen gridPen = new Pen(Color.Black, 1);
        for (int i = 0; i <= size; i++)
        {
            g.DrawLine(gridPen, GRID_X + i * cell, GRID_Y, GRID_X + i * cell, GRID_Y + GRID_SIZE);
            g.DrawLine(gridPen, GRID_X, GRID_Y + i * cell, GRID_X + GRID_SIZE, GRID_Y + i * cell);
        }

        // Символы
        Pen penX = new Pen(Color.Red, 3);
        Pen penO = new Pen(Color.Blue, 3);
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                if (board[i, j] == 0) continue;
                float x = GRID_X + j * cell;
                float y = GRID_Y + i * cell;
                float pad = cell * 0.2f;
                if (board[i, j] == 1)
                {
                    g.DrawLine(penX, x + pad, y + pad, x + cell - pad, y + cell - pad);
                    g.DrawLine(penX, x + cell - pad, y + pad, x + pad, y + cell - pad);
                }
                else
                {
                    g.DrawEllipse(penO, x + pad, y + pad, cell - 2 * pad, cell - 2 * pad);
                }
            }
        }

        // Выигрышная линия
        if (winLine != null)
        {
            Pen pen = new Pen(Color.Black, 4);
            float x1 = GRID_X + winLine[1] * cell + cell / 2;
            float y1 = GRID_Y + winLine[0] * cell + cell / 2;
            float x2 = GRID_X + winLine[3] * cell + cell / 2;
            float y2 = GRID_Y + winLine[2] * cell + cell / 2;
            g.DrawLine(pen, x1, y1, x2, y2);
        }
    }

    private void Form1_MouseClick(object sender, MouseEventArgs e)
    {
        if (gameOver) return;
        if (e.X < GRID_X || e.X > GRID_X + GRID_SIZE) return;
        if (e.Y < GRID_Y || e.Y > GRID_Y + GRID_SIZE) return;

        float cell = (float)GRID_SIZE / size;
        int col = (int)((e.X - GRID_X) / cell);
        int row = (int)((e.Y - GRID_Y) / cell);
        if (board[row, col] != 0) return;

        board[row, col] = currentPlayer;

        int[]? line = CheckWin(row, col, currentPlayer);
        if (line != null)
        {
            winLine = line;
            gameOver = true;
            if (currentPlayer == 1) { scoreP1++; labelScoreP1.Text = scoreP1.ToString(); }
            else { scoreP2++; labelScoreP2.Text = scoreP2.ToString(); }
            Invalidate();
            MessageBox.Show($"Игрок {currentPlayer} победил!");
            return;
        }

        if (IsBoardFull())
        {
            gameOver = true;
            Invalidate();
            MessageBox.Show("Ничья!");
            return;
        }

        currentPlayer = currentPlayer == 1 ? 2 : 1;
        Invalidate();
    }

    private bool IsBoardFull()
    {
        for (int i = 0; i < size; i++)
            for (int j = 0; j < size; j++)
                if (board[i, j] == 0) return false;
        return true;
    }

    private int[]? CheckWin(int row, int col, int player)
    {
        int[,] dirs = { { 0, 1 }, { 1, 0 }, { 1, 1 }, { 1, -1 } };
        for (int d = 0; d < 4; d++)
        {
            int dr = dirs[d, 0], dc = dirs[d, 1];

            // Идём назад до начала линии
            int r = row, c = col;
            while (r - dr >= 0 && r - dr < size && c - dc >= 0 && c - dc < size
                   && board[r - dr, c - dc] == player) { r -= dr; c -= dc; }

            // Считаем длину линии
            int sr = r, sc = c, cnt = 0;
            while (r >= 0 && r < size && c >= 0 && c < size && board[r, c] == player)
            {
                cnt++; r += dr; c += dc;
            }

            if (cnt >= winLen)
                return new int[] { sr, sc, sr + dr * (winLen - 1), sc + dc * (winLen - 1) };
        }
        return null;
    }
}
