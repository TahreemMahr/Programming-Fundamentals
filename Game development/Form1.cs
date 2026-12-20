using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Media;
using System.Windows.Forms;
using EZInput;
using DrawingPoint = System.Drawing.Point;

namespace Game_development
{
    public partial class Form1 : Form
    {
        List<PictureBox> Firelist = new List<PictureBox>();
        List<Label> EnemyList = new List<Label>();

        Timer gameTimer;

        Random random = new Random();

        SoundPlayer fireSound, explosionSound;
        SoundPlayer backgroundSound, clickSound, gameOverSound;


        Label scoreLabel, healthLabel, levelLabel;
        int score = 0, health = 100, level = 1;

        int playerSpeed = 16;
        int bulletSpeed = 22;
        int enemySpeed = 4;
        int enemyCounter = 0;
        int fireCooldown = 0;

        bool gameStarted = false;
        bool gameOver = false;

        public Form1()
        {
            InitializeComponent();
            if (myPlayer.Image != null)
            {
                myPlayer.Image = RemoveOuterBlackBackground(myPlayer.Image);
            }

            Text = "SKY STRIKE: AIR DEFENSE";
            ClientSize = new Size(850, 600);
            StartPosition = FormStartPosition.CenterScreen;

            BackColor = Color.Black;
            KeyPreview = true;

            myPlayer.SizeMode = PictureBoxSizeMode.Zoom;
            myPlayer.Visible = false;

            gameTimer = new Timer();
            gameTimer.Interval = 20;

            gameTimer.Tick += GameTimer_Tick;

            LoadSounds();
            CreateHUD();
            ShowStartScreen();
        }
        private Bitmap RemoveOuterBlackBackground(Image source)
        {
            Bitmap bmp = new Bitmap(source);
            int w = bmp.Width;
            int h = bmp.Height;

            Queue<DrawingPoint> queue = new Queue<DrawingPoint>();
            bool[,] visited = new bool[w, h];

            for (int x = 0; x < w; x++)
            {
                queue.Enqueue(new DrawingPoint(x, 0));
                queue.Enqueue(new DrawingPoint(x, h - 1));
            }

            for (int y = 0; y < h; y++)
            {
                queue.Enqueue(new DrawingPoint(0, y));
                queue.Enqueue(new DrawingPoint(w - 1, y));

            }

            while (queue.Count > 0)
            {
                DrawingPoint p = queue.Dequeue();
                int x = p.X;
                int y = p.Y;


                if (x < 0 || y < 0 || x >= w || y >= h)
                    continue;


                if (visited[x, y])
                    continue;


                visited[x, y] = true;


                Color c = bmp.GetPixel(x, y);

                if (c.R < 40 && c.G < 40 && c.B < 40)
                {

                    bmp.SetPixel(x, y, Color.Transparent);


                    queue.Enqueue(new DrawingPoint(x + 1, y));
                    queue.Enqueue(new DrawingPoint(x - 1, y));

                    queue.Enqueue(new DrawingPoint(x, y + 1));

                    queue.Enqueue(new DrawingPoint(x, y - 1));
                }
            }

            return bmp;
        }

        private SoundPlayer GetSound(string fileName)
        {
            string path = Path.Combine(
                Application.StartupPath, fileName);

            try
            {
                if (File.Exists(path))
                    return new SoundPlayer(path);
            }
            catch { }

            return null;
        }

        private void LoadSounds()
        {
            fireSound = GetSound("fire.wav");
            explosionSound = GetSound("explosion.wav");

            backgroundSound = GetSound("background.wav");
            clickSound = GetSound("click.wav");

            gameOverSound = GetSound("gameover.wav");

        }

        private void PlaySound(SoundPlayer sound)
        {
            try
            {
                if (sound != null)
                    sound.Play();
                else
                    System.Media.SystemSounds.Beep.Play();

            }
            catch { }
        }

        private void StopBackground()
        {
            try
            {
                if (backgroundSound != null)
                    backgroundSound.Stop();

            }
            catch { }
        }

        private Label MakeLabel(
            string text, int x, Color color)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new DrawingPoint(x, 10);

            label.AutoSize = true;
            label.ForeColor = color;
            label.Font = new Font("Arial", 12, FontStyle.Bold);

            label.Visible = false;
            Controls.Add(label);

            return label;
        }

        private Button MakeButton(
            string text, int y, EventHandler action)
        {
            Button button = new Button();
            button.Text = text;


            button.Size = new Size(190, 45);

            button.Location = new DrawingPoint(330, y);

            button.Font = new Font("Arial", 12, FontStyle.Bold);

            button.BackColor = Color.DarkBlue;

            button.ForeColor = Color.White;

            button.Tag = "menu";
            button.Click += action;


            Controls.Add(button);
            button.BringToFront();

            return button;

        }

        private void CreateHUD()
        {
            scoreLabel =  MakeLabel("SCORE: 0", 15, Color.White);

            healthLabel = MakeLabel("HEALTH: 100", 180, Color.Lime);

            levelLabel =  MakeLabel("LEVEL: 1", 370, Color.Yellow);
        }

        private void ClearMenu()
        {
            for (int i = Controls.Count - 1; i >= 0; i--)
            { 

                Control c = Controls[i];

                if (c.Tag != null && c.Tag.ToString() == "menu")
                {
                    Controls.Remove(c);
                    c.Dispose();


                }
            }
        }

        private void ShowStartScreen()

        {

            gameTimer.Stop();
            StopBackground();
            ClearMenu();

            ClearGameObjects();


            gameStarted = false;
            gameOver = false;
            myPlayer.Visible = false;


            scoreLabel.Visible = false;
            healthLabel.Visible = false;
            levelLabel.Visible = false;


            Label title = new Label();

            title.Text = "SKY STRIKE";
            title.AutoSize = true;

            title.Location = new DrawingPoint(275, 130);

            title.ForeColor = Color.Cyan;

            title.Font = new Font("Arial", 34, FontStyle.Bold);

            title.Tag = "menu";

            Controls.Add(title);


            Label subtitle = new Label();
            subtitle.Text = "AIR DEFENSE";
            subtitle.AutoSize = true;
            subtitle.Location = new DrawingPoint(340, 190);
            subtitle.ForeColor = Color.White;
            subtitle.Font = new Font("Arial", 18, FontStyle.Bold);
            subtitle.Tag = "menu";
            Controls.Add(subtitle);

            MakeButton("START GAME", 290, StartButton_Click);

        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            PlaySound(clickSound);
            StartGame();

        }

        private void StartGame()
        {
            gameTimer.Stop();
            ClearMenu();
            ClearGameObjects();


            score = 0;
            health = 100;
            level = 1;
            enemyCounter = 0;
            fireCooldown = 0;
            enemySpeed = 4;

            gameStarted = true;
            gameOver = false;


            myPlayer.Location = new DrawingPoint(
                (ClientSize.Width - myPlayer.Width) / 2,
                ClientSize.Height - myPlayer.Height - 20);


            myPlayer.Visible = true;
            myPlayer.BringToFront();


            scoreLabel.Visible = true;
            healthLabel.Visible = true;
            levelLabel.Visible = true;


            UpdateHUD();

            try
            {
                if (backgroundSound != null)
                    backgroundSound.PlayLooping();

            }
            catch { }

            gameTimer.Start();

        }
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!gameStarted || gameOver)
                return;


            MovePlayer();
            MoveBullets();
            MoveEnemies();


            enemyCounter++;

            if (enemyCounter >= 50)
            {
                CreateEnemy();
                enemyCounter = 0;
            }

            if (fireCooldown > 0)
                fireCooldown--;


            int newLevel = score / 100 + 1;

            if (newLevel > level)
            {
                level = newLevel;
                enemySpeed = Math.Min(12, 4 + level - 1);

            }

            UpdateHUD();

        }

        private void MovePlayer()
        {
            int x = myPlayer.Left;
            int y = myPlayer.Top;


            if (Keyboard.IsKeyPressed(Key.LeftArrow))
                x -= playerSpeed;

            if (Keyboard.IsKeyPressed(Key.RightArrow))
                x += playerSpeed;

            if (Keyboard.IsKeyPressed(Key.UpArrow))
                y -= playerSpeed;


            if (Keyboard.IsKeyPressed(Key.DownArrow))
                y += playerSpeed;


            x = Math.Max(0, Math.Min(
                x, ClientSize.Width - myPlayer.Width));

            y = Math.Max(40, Math.Min(
                y, ClientSize.Height - myPlayer.Height));


            myPlayer.Location = new DrawingPoint(x, y);


            if (Keyboard.IsKeyPressed(Key.Space) &&
                fireCooldown == 0)
            {
                CreateBullet();

                fireCooldown = 8;

            }
        }

        private void CreateBullet()
        {
            PictureBox bullet = new PictureBox();

            bullet.Size = new Size(8, 20);
            bullet.BackColor = Color.Yellow;


            bullet.Location = new DrawingPoint(
                myPlayer.Left + myPlayer.Width / 2 - 4,
                myPlayer.Top - 20);


            Controls.Add(bullet);
            bullet.BringToFront();
            Firelist.Add(bullet);

            PlaySound(fireSound);

        }

        private void MoveBullets()
        {
            for (int i = Firelist.Count - 1; i >= 0; i--)
            {

                PictureBox bullet = Firelist[i];
                bullet.Top -= bulletSpeed;


                if (bullet.Bottom < 0)
                {
                    Controls.Remove(bullet);
                    Firelist.RemoveAt(i);
                    bullet.Dispose();

                }
            }
        }

        private void CreateEnemy()
        {
            Label enemy = new Label();


            enemy.Text = "ENEMY";
            enemy.Font = new Font("Arial", 30, FontStyle.Bold);
            enemy.ForeColor = Color.Red;
            enemy.TextAlign = ContentAlignment.MiddleCenter;
            enemy.Size = new Size(55, 45);

            int maxX = Math.Max(1, ClientSize.Width - enemy.Width);


            enemy.Location = new DrawingPoint(
                random.Next(0, maxX), 45);


            Controls.Add(enemy);
            enemy.BringToFront();
            EnemyList.Add(enemy);
        }

        private void MoveEnemies()
        {
            for (int i = EnemyList.Count - 1; i >= 0; i--)
            {
                Label enemy = EnemyList[i];
                enemy.Top += enemySpeed;

                if (enemy.Bounds.IntersectsWith(myPlayer.Bounds))
                {
                    RemoveEnemy(enemy);
                    health -= 10;
                    PlaySound(explosionSound);

                    if (health <= 0)
                    {
                        health = 0;
                        EndGame();
                        return;
                    }

                    continue;
                }

                if (enemy.Top > ClientSize.Height)
                {
                    RemoveEnemy(enemy);
                    health -= 10;

                    if (health <= 0)
                    {

                        health = 0;
                        EndGame();
                        return;
                    }

                    continue;
                }

                for (int j = Firelist.Count - 1; j >= 0; j--)
                {
                    PictureBox bullet = Firelist[j];

                    if (bullet.Bounds.IntersectsWith(enemy.Bounds))
                    {
                        Controls.Remove(bullet);
                        Firelist.RemoveAt(j);
                        bullet.Dispose();

                        RemoveEnemy(enemy);
                        score += 10;

                        PlaySound(explosionSound);
                        break;
                    }
                }
            }
        }

        private void RemoveEnemy(Label enemy)
        {
            EnemyList.Remove(enemy);
            Controls.Remove(enemy);

            enemy.Dispose();
        }

        private void ClearGameObjects()
        {
            foreach (PictureBox bullet in Firelist)
            {
                Controls.Remove(bullet);
                bullet.Dispose();
            }

            Firelist.Clear();

            foreach (Label enemy in EnemyList)
            {
                Controls.Remove(enemy);
                enemy.Dispose();
            }

            EnemyList.Clear();
        }

        private void UpdateHUD()
        {
            scoreLabel.Text = "SCORE: " + score;

            healthLabel.Text = "HEALTH: " + health;

            levelLabel.Text = "LEVEL: " + level;
        }

        private void EndGame()
        {
            if (gameOver)
                return;

            gameOver = true;
            gameStarted = false;

            gameTimer.Stop();
            StopBackground();

            myPlayer.Visible = false;
            scoreLabel.Visible = false;

            healthLabel.Visible = false;

            levelLabel.Visible = false;

            ClearGameObjects();
            PlaySound(gameOverSound);


            Label title = new Label();
            title.Text = "GAME OVER";

            title.AutoSize = true;

            title.Location = new DrawingPoint(280, 150);
            title.ForeColor = Color.Red;

            title.Font = new Font("Arial", 32, FontStyle.Bold);
            title.Tag = "menu";

            Controls.Add(title);

            Label finalScore = new Label();
            finalScore.Text = "YOUR SCORE: " + score;
            finalScore.AutoSize = true;

            finalScore.Location = new DrawingPoint(335, 220);
            finalScore.ForeColor = Color.Yellow;

            finalScore.Font = new Font("Arial", 16, FontStyle.Bold);
            finalScore.Tag = "menu";

            Controls.Add(finalScore);

            MakeButton("TRY AGAIN", 290, TryAgain_Click);
            MakeButton("MAIN MENU", 350, MainMenu_Click);
        }

        private void TryAgain_Click(object sender, EventArgs e)
        {
            PlaySound(clickSound);
            StartGame();
        }

        private void MainMenu_Click(object sender, EventArgs e)
        {
            PlaySound(clickSound);
            ShowStartScreen();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
        }

        private void Form1_FormClosing(
            object sender, FormClosingEventArgs e)
        {
            gameTimer.Stop();
            StopBackground();

        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            gameTimer.Stop();
            StopBackground();
            base.OnFormClosing(e);

        }
    }
} 