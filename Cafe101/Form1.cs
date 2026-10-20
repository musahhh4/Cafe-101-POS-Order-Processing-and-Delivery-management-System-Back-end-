using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace Cafe101
{
    // ════════════════════════════════════════════════════════════════
    //  Login — split layout (image left, sign-in card right)
    //
    //  SIDE IMAGE: add  login_side.jpg  to the Resources folder
    //  (Copy to Output Directory = Copy if newer). If it isn't there,
    //  register_side.jpg is used, and if that is missing too a brown
    //  gradient is shown.
    //
    //  Uses the controls defined in Form2.cs (BufferedPanel, UnderlineText,
    //  RoundButton, Theme, Gfx), so both screens look the same.
    //
    //  LOGIN RULES
    //  Cashier, HeadChef, Manager and Owner can sign in.
    //  Customers (and any unknown role) are rejected.
    // ════════════════════════════════════════════════════════════════
    public partial class Form1 : Form
    {
        static readonly Color C_Gold = Color.FromArgb(196, 154, 82);

        // ── Layout ──
        const int CardW = 480;
        const int CardPad = 40;
        const int InnerW = CardW - 2 * CardPad;   // 400
        const int InputH = 34;

        readonly Font _inputFont = new Font("Segoe UI", 10.5f);

        BufferedPanel _side, _right, _card;
        Image _sideImage;

        UnderlineText _txtEmail, _txtPass;
        RoundButton _btnLogin, _btnReg;
        Label _lblError;
        CheckBox _chkRemember;

        public Form1()
        {
            InitializeComponent();
            BuildUI();
        }

        // ═══════════════════════════════════════════════════════════
        void BuildUI()
        {
            Text = "Café 101 — Login";
            Size = new Size(1280, 800);
            MinimumSize = new Size(960, 640);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            BackColor = Theme.FieldBack;
            DoubleBuffered = true;

            _sideImage = LoadSideImage();

            _side = new BufferedPanel { BackColor = Theme.BrownDark };
            _side.Paint += PaintSide;
            Controls.Add(_side);

            _right = new BufferedPanel { BackColor = Theme.FieldBack };
            Controls.Add(_right);

            BuildCard();

            ClientSizeChanged += (s, e) => LayoutPanels();
            Shown += (s, e) => LayoutPanels();
            LayoutPanels();
        }

        void LayoutPanels()
        {
            int w = ClientSize.Width, h = ClientSize.Height;
            if (w <= 0 || h <= 0) return;

            int sideW = Math.Max(380, (int)(w * 0.44));
            _side.SetBounds(0, 0, sideW, h);
            _right.SetBounds(sideW, 0, w - sideW, h);

            _card.Location = new Point(
                Math.Max(0, (_right.Width - _card.Width) / 2),
                Math.Max(12, (_right.Height - _card.Height) / 2));
            _side.Invalidate();
        }

        static Image LoadSideImage()
        {
            try
            {
                string[] names = {
                    "login_side.jpg", "login_side.jpeg", "login_side.png",
                    "register_side.jpg", "register_side.jpeg", "register_side.png"
                };
                foreach (string n in names)
                {
                    string p = Path.Combine(Application.StartupPath, "Resources", n);
                    if (File.Exists(p))
                    {
                        using (var tmp = Image.FromFile(p))
                            return new Bitmap(tmp);        // copy, so the file isn't locked
                    }
                }
            }
            catch { /* fall back to the gradient */ }
            return null;
        }

        // ═══════════════════════════════════════════════════════════
        //  LEFT – photo + overlay + welcome text
        // ═══════════════════════════════════════════════════════════
        void PaintSide(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            var r = ((Control)sender).ClientRectangle;
            if (r.Width < 2 || r.Height < 2) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            if (_sideImage != null)
            {
                float scale = Math.Max((float)r.Width / _sideImage.Width, (float)r.Height / _sideImage.Height);
                float w = _sideImage.Width * scale, h = _sideImage.Height * scale;
                g.DrawImage(_sideImage, (r.Width - w) / 2f, (r.Height - h) / 2f, w, h);
            }
            else
            {
                using (var br = new LinearGradientBrush(r, Theme.BrownDark, Theme.Brown, 60f))
                    g.FillRectangle(br, r);
            }

            using (var ov = new LinearGradientBrush(r, Color.FromArgb(40, Theme.BrownDark),
                                                        Color.FromArgb(215, Theme.BrownDark), 90f))
                g.FillRectangle(ov, r);

            int x = 56;

            // Brand
            using (var f = new Font("Segoe UI", 15f, FontStyle.Bold))
                g.DrawString("☕  CAFÉ 101", f, Brushes.White, x, 44);
            using (var f = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (var b = new SolidBrush(C_Gold))
                g.DrawString("ORDER & DELIVERY MANAGEMENT SYSTEM", f, b, x, 76);

            // Headline
            int baseY = (int)(r.Height * 0.50);
            using (var f = new Font("Segoe UI", 10f))
                g.DrawString("Where technology meets taste", f, Brushes.White, x, baseY);
            using (var f = new Font("Segoe UI", 27f))
                g.DrawString("Smarter ordering,\nfaster service.", f, Brushes.White,
                    new RectangleF(x, baseY + 28, r.Width - x * 2, 130));

            // Footer
            using (var f = new Font("Segoe UI", 9f, FontStyle.Bold))
            using (var b = new SolidBrush(C_Gold))
                g.DrawString("Proudly on UKZN Westville Campus", f, b, x, r.Height - 78);
            using (var f = new Font("Segoe UI", 8.5f))
            using (var b = new SolidBrush(Color.FromArgb(210, Color.White)))
            {
                g.DrawString("Serving students & staff with excellence.", f, b, x, r.Height - 56);
                g.DrawString(DateTime.Now.ToString("dddd, dd MMMM yyyy"), f, b, x, r.Height - 36);
            }
        }

        // ═══════════════════════════════════════════════════════════
        //  RIGHT – sign-in card
        // ═══════════════════════════════════════════════════════════
        void AddLabel(string text, int x, int y)
        {
            _card.Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Theme.LabelText,
                BackColor = Color.White
            });
        }

        UnderlineText AddText(string label, int x, int y, int width, bool password = false)
        {
            AddLabel(label, x, y);
            var t = new UnderlineText(password, _inputFont)
            {
                Location = new Point(x, y + 22),
                Size = new Size(width, InputH)
            };
            _card.Controls.Add(t);
            return t;
        }

        void BuildCard()
        {
            _card = new BufferedPanel { BackColor = Theme.FieldBack };
            _card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = Gfx.Rounded(new Rectangle(0, 0, _card.Width - 1, _card.Height - 1), 22))
                {
                    g.FillPath(Brushes.White, path);
                    using (var pen = new Pen(Color.FromArgb(120, Color.Silver)))
                        g.DrawPath(pen, path);
                }
            };
            _right.Controls.Add(_card);

            // Title
            _card.Controls.Add(new Label
            {
                Text = "Welcome Back!",
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Theme.BrownDark,
                BackColor = Color.White,
                AutoSize = false,
                Size = new Size(CardW, 44),
                Location = new Point(0, 32),
                TextAlign = ContentAlignment.MiddleCenter
            });
            _card.Controls.Add(new Label
            {
                Text = "Sign in to continue to Café 101 POS",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Theme.LabelText,
                BackColor = Color.White,
                AutoSize = false,
                Size = new Size(CardW, 22),
                Location = new Point(0, 78),
                TextAlign = ContentAlignment.MiddleCenter
            });

            int y = 128;

            // Email
            _txtEmail = AddText("Email Address:", CardPad, y, InnerW);
            y += 70;

            // Password + show/hide eye
            _txtPass = AddText("Password:", CardPad, y, InnerW, password: true);
            _txtPass.RightInset = 34;
            var eye = new EyeToggle { Location = new Point(InnerW - 30, 5) };
            eye.Click += (s, e) => { _txtPass.SetRevealed(eye.Revealed); _txtPass.Box.Focus(); };
            _txtPass.Controls.Add(eye);
            y += 70;

            // Remember me + Forgot password
            _chkRemember = new CheckBox
            {
                Text = "Remember me",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Theme.LabelText,
                BackColor = Color.White,
                Location = new Point(CardPad, y),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            _card.Controls.Add(_chkRemember);

            var lnkForgot = new LinkLabel
            {
                Text = "Forgot password?",
                Font = new Font("Segoe UI", 9.5f),
                LinkColor = Theme.Brown,
                ActiveLinkColor = Theme.BrownDark,
                VisitedLinkColor = Theme.Brown,
                BackColor = Color.White,
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            lnkForgot.Location = new Point(CardPad + InnerW - lnkForgot.PreferredWidth, y + 2);
            lnkForgot.LinkClicked += (s, e) => new ResetPassword().ShowDialog();
            _card.Controls.Add(lnkForgot);
            y += 36;

            // Error label (hidden until needed)
            _lblError = new Label
            {
                Location = new Point(CardPad, y),
                Size = new Size(InnerW, 30),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(185, 40, 40),
                BackColor = Color.FromArgb(255, 235, 235),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Visible = false
            };
            _card.Controls.Add(_lblError);
            y += 40;

            // Sign In
            _btnLogin = new RoundButton
            {
                Text = "→   Sign In",
                Location = new Point(CardPad, y),
                Size = new Size(InnerW, 48),
                NormalColor = Theme.Brown,
                HoverColor = Theme.BrownDark,
                ForeColor = Color.White,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold)
            };
            _btnLogin.Click += BtnLogin_Click;
            _card.Controls.Add(_btnLogin);
            y += 48 + 18;

            // "or" divider
            var orPanel = new BufferedPanel { Location = new Point(CardPad, y), Size = new Size(InnerW, 22), BackColor = Color.White };
            orPanel.Paint += (s, e) =>
            {
                using (var p = new Pen(Theme.Line))
                {
                    e.Graphics.DrawLine(p, 0, 11, InnerW / 2 - 20, 11);
                    e.Graphics.DrawLine(p, InnerW / 2 + 20, 11, InnerW, 11);
                }
                TextRenderer.DrawText(e.Graphics, "or", new Font("Segoe UI", 9f),
                    new Rectangle(0, 0, InnerW, 22), Theme.LabelText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            _card.Controls.Add(orPanel);
            y += 22 + 14;

            // Create New Account (opens the Manager account form)
            _btnReg = new RoundButton
            {
                Text = "Create New Account",
                Outline = true,
                Location = new Point(CardPad, y),
                Size = new Size(InnerW, 46),
                ForeColor = Theme.Brown,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 11f)
            };
            _btnReg.Click += (s, e) => new Form2().ShowDialog();
            _card.Controls.Add(_btnReg);
            y += 46;

            _card.Size = new Size(CardW, y + 36);

            // Enter key signs in
            KeyEventHandler enter = (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; BtnLogin_Click(s, e); }
            };
            _txtEmail.Box.KeyDown += enter;
            _txtPass.Box.KeyDown += enter;
        }

        // ═══════════════════════════════════════════════════════════
        //  LOGIN
        //  Allowed: Cashier, HeadChef, Manager, Owner
        //  Blocked: Customer and any unknown role
        // ═══════════════════════════════════════════════════════════
        void BtnLogin_Click(object sender, EventArgs e)
        {
            _lblError.Visible = false;
            string email = _txtEmail.Text.Trim();
            string pw = _txtPass.Text;

            if (string.IsNullOrEmpty(email)) { ShowErr("⚠  Please enter your email address."); return; }
            if (!email.Contains("@")) { ShowErr("⚠  Enter a valid email address."); return; }
            if (string.IsNullOrEmpty(pw)) { ShowErr("⚠  Please enter your password."); return; }

            _btnLogin.Enabled = false; _btnLogin.Text = "Signing in..."; Cursor = Cursors.WaitCursor;
            try
            {
                string role = DatabaseHelper.Login(email, pw);
                if (role == null) { ShowErr("⚠  Incorrect email or password."); return; }

                Form next;
                switch (role)
                {
                    case "Manager": next = new Manager(); break;
                    case "Owner": next = new OwnerDashboard(); break;
                    case "HeadChef": next = new HeadChef(); break;
                    case "Cashier": next = new Cashier(); break;
                    case "Customer":
                        ShowErr("⚠  Customers cannot log in to this system.");
                        return;
                    default:
                        ShowErr("⚠  This account type cannot sign in to this system.");
                        return;
                }

                next.FormClosed += (s2, e2) => Close();
                next.Show(); Hide();
            }
            catch { ShowErr("⚠  Connection error. Check your network."); }
            finally { _btnLogin.Enabled = true; _btnLogin.Text = "→   Sign In"; Cursor = Cursors.Default; }
        }

        void ShowErr(string msg) { _lblError.Text = msg; _lblError.Visible = true; }
    }

    // Small eye icon that shows / hides the password
    internal class EyeToggle : Control
    {
        public bool Revealed { get; private set; }

        public EyeToggle()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            Cursor = Cursors.Hand;
            TabStop = false;
            Size = new Size(28, 24);
        }

        protected override void OnClick(EventArgs e)
        {
            Revealed = !Revealed;
            Invalidate();
            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int cx = Width / 2, cy = Height / 2;

            using (var pen = new Pen(Theme.Brown, 1.6f))
            using (var br = new SolidBrush(Theme.Brown))
            {
                g.DrawEllipse(pen, cx - 9, cy - 5, 18, 10);   // eye outline
                g.FillEllipse(br, cx - 3, cy - 3, 6, 6);      // pupil
                if (!Revealed)
                    g.DrawLine(pen, cx - 9, cy + 7, cx + 9, cy - 7);   // slash = hidden
            }
        }
    }

    // ── Double-buffered panel to eliminate flicker (used by other screens too) ──
    class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel() { DoubleBuffered = true; ResizeRedraw = true; }
    }
}