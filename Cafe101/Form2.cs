using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace Cafe101
{
    // ════════════════════════════════════════════════════════════════
    //  Create Account — split layout (image left, form right)
    //
    //  WHO CAN CREATE WHAT
    //    • Opened from the login page (nobody signed in):
    //        Role is locked to "Manager".
    //    • Opened by a signed-in Manager (Manager screen → Staff → Add Staff):
    //        Role can be Cashier, HeadChef, Manager or Owner.
    //    The same rule is enforced again in DatabaseHelper.RegisterUser.
    //
    //  SIDE IMAGE: add a picture named  register_side.jpg  (or .png)
    //  to the project's Resources folder, then in Solution Explorer
    //  select it → Properties → "Copy to Output Directory" = "Copy if newer".
    //  If no image is found, a brown gradient is shown instead.
    // ════════════════════════════════════════════════════════════════
    public partial class Form2 : Form
    {
        // All staff roles a signed-in Manager may create
        private static readonly string[] StaffRoles = { "Cashier", "HeadChef", "Manager", "Owner" };

        // True when a Manager is currently signed in
        private readonly bool isManagerSignedIn;

        // ── Layout ──
        private const int FormW = 1020;
        private const int SideW = 380;          // image panel width
        private const int CardW = 560;          // form card width
        private const int CardPad = 36;
        private const int Gap = 24;             // gap between two columns
        private const int InnerW = CardW - 2 * CardPad;     // full-width field (488)
        private const int ColW = (InnerW - Gap) / 2;        // half-width field (232)
        private const int InputH = 34;

        private readonly Font inputFont = new Font("Segoe UI", 10.5f);

        private BufferedPanel card;
        private Image sideImage;

        private UnderlineText txtFirstName, txtLastName, txtEmail, txtPhone;
        private UnderlineText txtPassword, txtConfirm, txtAddress;
        private UnderlineSelect cmbRole, cmbGender;
        private UnderlineDate dtpDob;
        private RoundButton btnCreate, btnBack;
        private Label lblMsg;

        public Form2()
        {
            isManagerSignedIn = string.Equals(DatabaseHelper.CurrentUserRole, "Manager",
                                              StringComparison.OrdinalIgnoreCase);
            InitializeComponent();
            BuildUI();
        }

        // ───────────────────────── Helpers ─────────────────────────

        private static Image LoadSideImage()
        {
            try
            {
                string[] names = { "register_side.jpg", "register_side.jpeg", "register_side.png" };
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

        private void AddLabel(string text, int x, int y)
        {
            card.Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Theme.LabelText,
                BackColor = Color.White
            });
        }

        private UnderlineText AddText(string label, int x, int y, int width, bool password = false)
        {
            AddLabel(label, x, y);
            var t = new UnderlineText(password, inputFont)
            {
                Location = new Point(x, y + 22),
                Size = new Size(width, InputH)
            };
            card.Controls.Add(t);
            return t;
        }

        private UnderlineSelect AddSelect(string label, int x, int y, int width, params string[] items)
        {
            AddLabel(label, x, y);
            var s = new UnderlineSelect
            {
                Location = new Point(x, y + 22),
                Size = new Size(width, InputH),
                Font = inputFont
            };
            s.SetItems(items);
            card.Controls.Add(s);
            return s;
        }

        // ───────────────────────── Build the form ─────────────────────────

        private void BuildUI()
        {
            this.Text = isManagerSignedIn ? "Café 101 — Add Staff Account"
                                          : "Café 101 — Create Manager Account";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Theme.FieldBack;
            this.Font = new Font("Segoe UI", 10f);
            this.DoubleBuffered = true;

            sideImage = LoadSideImage();

            // ── Left: image panel ──
            var side = new BufferedPanel { Location = new Point(0, 0), BackColor = Theme.BrownDark };
            side.Paint += PaintSide;
            this.Controls.Add(side);

            btnBack = new RoundButton
            {
                Text = isManagerSignedIn ? "Cancel" : "Back to login",
                Outline = true,
                Size = new Size(150, 38),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };
            btnBack.Click += (s, e) => this.Close();
            side.Controls.Add(btnBack);

            // ── Right: form card ──
            card = new BufferedPanel { BackColor = Theme.FieldBack };
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = Gfx.Rounded(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 22))
                {
                    g.FillPath(Brushes.White, path);
                    using (var pen = new Pen(Color.FromArgb(120, Color.Silver)))
                        g.DrawPath(pen, path);
                }
            };
            this.Controls.Add(card);

            card.Controls.Add(new Label
            {
                Text = isManagerSignedIn ? "Add staff account" : "Create account",
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Theme.BrownDark,
                BackColor = Color.White,
                AutoSize = false,
                Size = new Size(CardW, 40),
                Location = new Point(0, 26),
                TextAlign = ContentAlignment.MiddleCenter
            });
            card.Controls.Add(new Label
            {
                Text = isManagerSignedIn
                    ? "Choose a role for the new staff member. It takes less than a minute."
                    : "Add a new manager account. It takes less than a minute.",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Theme.LabelText,
                BackColor = Color.White,
                AutoSize = false,
                Size = new Size(CardW, 22),
                Location = new Point(0, 68),
                TextAlign = ContentAlignment.MiddleCenter
            });

            int rowH = 22 + InputH + 14;       // label + input + spacing
            int x2 = CardPad + ColW + Gap;   // x of the right-hand column
            int y = 112;

            // Row 1: First + Last name
            txtFirstName = AddText("First Name:", CardPad, y, ColW);
            txtLastName = AddText("Last Name:", x2, y, ColW);
            y += rowH;

            // Row 2: Email
            txtEmail = AddText("Email Address:", CardPad, y, InnerW);
            y += rowH;

            // Row 3: Phone + Gender
            txtPhone = AddText("Phone Number:", CardPad, y, ColW);
            cmbGender = AddSelect("Gender:", x2, y, ColW, "Male", "Female", "Other", "Prefer not to say");
            y += rowH;

            // Row 4: Date of birth + Role
            AddLabel("Date of Birth:", CardPad, y);
            dtpDob = new UnderlineDate
            {
                Location = new Point(CardPad, y + 22),
                Size = new Size(ColW, InputH),
                Font = inputFont,
                Value = new DateTime(1995, 1, 1)
            };
            card.Controls.Add(dtpDob);

            if (isManagerSignedIn)
            {
                // Signed-in Manager: all staff roles are available
                cmbRole = AddSelect("Role:", x2, y, ColW, StaffRoles);
                cmbRole.Enabled = true;
            }
            else
            {
                // Login page: Manager is the only option and it can't be changed
                cmbRole = AddSelect("Role:", x2, y, ColW, "Manager");
                cmbRole.Enabled = false;
            }
            y += rowH;

            // Row 5: Password + Confirm
            txtPassword = AddText("Password:", CardPad, y, ColW, password: true);
            txtConfirm = AddText("Confirm Password:", x2, y, ColW, password: true);
            y += rowH;

            // Row 6: Address
            txtAddress = AddText("Address (optional):", CardPad, y, InnerW);
            y += rowH;

            // Message label
            lblMsg = new Label
            {
                Location = new Point(CardPad, y),
                Size = new Size(InnerW, 30),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Visible = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            card.Controls.Add(lblMsg);
            y += 38;

            // Create button
            btnCreate = new RoundButton
            {
                Text = isManagerSignedIn ? "✔  CREATE ACCOUNT" : "✔  CREATE MANAGER ACCOUNT",
                Location = new Point(CardPad, y),
                Size = new Size(InnerW, 48),
                NormalColor = Theme.Brown,
                HoverColor = Theme.BrownDark,
                ForeColor = Color.White,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold)
            };
            btnCreate.Click += BtnCreate_Click;
            card.Controls.Add(btnCreate);

            // ── Final sizing ──
            card.Size = new Size(CardW, y + 48 + 34);
            int formH = card.Height + 56;
            card.Location = new Point(SideW + (FormW - SideW - CardW) / 2, 28);
            side.Size = new Size(SideW, formH);
            btnBack.Location = new Point(40, (int)(formH * 0.52) + 28 + 96 + 12);
            this.ClientSize = new Size(FormW, formH);
        }

        // Left panel: photo (cover-fit) + brown overlay + welcome text
        private void PaintSide(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            var r = ((Control)sender).ClientRectangle;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            if (sideImage != null)
            {
                float scale = Math.Max((float)r.Width / sideImage.Width, (float)r.Height / sideImage.Height);
                float w = sideImage.Width * scale, h = sideImage.Height * scale;
                g.DrawImage(sideImage, (r.Width - w) / 2f, (r.Height - h) / 2f, w, h);
            }
            else
            {
                using (var br = new LinearGradientBrush(r, Theme.BrownDark, Theme.Brown, 60f))
                    g.FillRectangle(br, r);
            }

            using (var ov = new LinearGradientBrush(r, Color.FromArgb(40, Theme.BrownDark),
                                                        Color.FromArgb(215, Theme.BrownDark), 90f))
                g.FillRectangle(ov, r);

            using (var f = new Font("Segoe UI", 13f, FontStyle.Bold))
                g.DrawString("☕  CAFÉ 101", f, Brushes.White, 40, 34);

            int baseY = (int)(r.Height * 0.52);
            using (var f = new Font("Segoe UI", 10f))
                g.DrawString("Manage, serve and grow", f, Brushes.White, 40, baseY);
            using (var f = new Font("Segoe UI", 26f))
                g.DrawString("Run your café\nwith confidence", f, Brushes.White,
                    new RectangleF(40, baseY + 28, r.Width - 80, 110));
        }

        // ───────────────────────── Logic ─────────────────────────

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            lblMsg.Visible = false;
            string fn = txtFirstName.Text.Trim(), ln = txtLastName.Text.Trim();
            string em = txtEmail.Text.Trim(), ph = txtPhone.Text.Trim();
            string pw = txtPassword.Text, cf = txtConfirm.Text;
            string ad = txtAddress.Text.Trim();

            // Not signed in as Manager → the role is always Manager, whatever the UI says.
            // Signed-in Manager → the role chosen in the dropdown.
            string role = isManagerSignedIn ? cmbRole.Text : "Manager";

            if (string.IsNullOrEmpty(fn)) { Msg("First name is required.", true); return; }
            if (string.IsNullOrEmpty(ln)) { Msg("Last name is required.", true); return; }
            if (string.IsNullOrEmpty(em)) { Msg("Email is required.", true); return; }
            if (!em.Contains("@")) { Msg("Enter a valid email.", true); return; }
            if (string.IsNullOrEmpty(role)) { Msg("Please select a role.", true); return; }
            if (string.IsNullOrEmpty(pw)) { Msg("Password is required.", true); return; }
            if (pw.Length < 6) { Msg("Minimum 6 characters.", true); return; }
            if (pw != cf) { Msg("Passwords do not match.", true); return; }

            btnCreate.Enabled = false;
            try
            {
                bool ok = DatabaseHelper.RegisterUser(fn, ln, em, ph, pw,
                    role, cmbGender.Text, dtpDob.Value, ad);
                if (ok)
                {
                    Msg($"✔  {fn} {ln} ({role}) created successfully!", false);
                    var t = new Timer { Interval = 2000 };
                    t.Tick += (s, ev) => { t.Stop(); this.Close(); };
                    t.Start();
                }
                else Msg("⚠  An account with this email already exists.", true);
            }
            catch (Exception ex) { Msg("Error: " + ex.Message, true); }
            finally { btnCreate.Enabled = true; }
        }

        private void Msg(string text, bool isError)
        {
            lblMsg.Text = text;
            lblMsg.ForeColor = isError ? Color.FromArgb(180, 50, 50) : Color.FromArgb(50, 130, 50);
            lblMsg.BackColor = isError ? Color.FromArgb(255, 240, 240) : Color.FromArgb(240, 255, 240);
            lblMsg.Visible = true;
        }

        private void label5_Click(object s, EventArgs e) { }
        private void label6_Click(object s, EventArgs e) { }
        private void Form2_Load(object s, EventArgs e) { }
    }

    // ════════════════════════════════════════════════════════════════
    //  Custom-drawn controls (these give the modern "website" look)
    // ════════════════════════════════════════════════════════════════

    internal static class Theme
    {
        public static readonly Color Brown = Color.FromArgb(111, 78, 55);
        public static readonly Color BrownDark = Color.FromArgb(74, 50, 37);
        public static readonly Color LabelText = Color.FromArgb(70, 50, 35);
        public static readonly Color FieldBack = Color.FromArgb(252, 250, 248);
        public static readonly Color Line = Color.Silver;
    }

    internal static class Gfx
    {
        public static GraphicsPath Rounded(Rectangle r, int radius)
        {
            int d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    internal class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }
    }

    // Pill-shaped button (solid, or outlined for use over the photo)
    internal class RoundButton : Control
    {
        private bool hover, down;

        public bool Outline { get; set; }
        public Color NormalColor { get; set; } = Theme.Brown;
        public Color HoverColor { get; set; } = Theme.BrownDark;

        public RoundButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable | ControlStyles.StandardClick |
                     ControlStyles.SupportsTransparentBackColor, true);
            TabStop = true;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; down = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); down = true; Invalidate(); }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); down = false; Invalidate(); }
        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            if (e.KeyCode == Keys.Space && Enabled) OnClick(EventArgs.Empty);
        }

        // Repaint when the text or enabled state changes
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using (var path = Gfx.Rounded(rect, Height / 2))
            {
                if (Outline)
                {
                    if (hover)
                        using (var hb = new SolidBrush(Color.FromArgb(45, ForeColor)))
                            g.FillPath(hb, path);
                    using (var pen = new Pen(ForeColor, 1.3f))
                        g.DrawPath(pen, path);
                }
                else
                {
                    Color c = (hover || down) ? HoverColor : NormalColor;
                    if (!Enabled) c = Color.FromArgb(160, c);
                    using (var fb = new SolidBrush(c))
                        g.FillPath(fb, path);
                }
            }

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }
    }

    // Text box with only an underline (brown + thicker while typing)
    internal class UnderlineText : Panel
    {
        private readonly TextBox box;
        private readonly bool isPassword;
        private int rightInset;

        // The real text box inside (for key events / focus)
        public TextBox Box { get { return box; } }

        // Space kept free on the right (e.g. for a show/hide-password icon)
        public int RightInset
        {
            get { return rightInset; }
            set { rightInset = value; PositionBox(); }
        }

        // Show or hide the characters of a password field
        public void SetRevealed(bool revealed)
        {
            if (isPassword && box != null) box.PasswordChar = revealed ? '\0' : '●';
        }

        public UnderlineText(bool password, Font font)
        {
            isPassword = password;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;

            box = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Font = font,
                PasswordChar = password ? '●' : '\0'
            };
            box.Enter += (s, e) => Invalidate();
            box.Leave += (s, e) => Invalidate();
            Click += (s, e) => box.Focus();
            Controls.Add(box);
        }

        public override string Text
        {
            get { return box == null ? "" : box.Text; }
            set { if (box != null) box.Text = value; }
        }

        private void PositionBox()
        {
            if (box == null) return;
            box.Location = new Point(2, Math.Max(0, Height - 6 - box.Height));
            box.Width = Math.Max(10, Width - 4 - rightInset);
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            PositionBox();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            bool active = box != null && box.Focused;
            using (var b = new SolidBrush(active ? Theme.Brown : Theme.Line))
                e.Graphics.FillRectangle(b, 0, Height - (active ? 2 : 1), Width, active ? 2 : 1);
        }
    }

    // Base for the underline drop-down style fields (list + date)
    internal abstract class UnderlineDrop : Control
    {
        private bool isOpen;

        protected abstract string DisplayText { get; }
        protected abstract void ShowDropDown();
        protected virtual void Step(int delta) { }

        protected UnderlineDrop()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);
            TabStop = true;
            BackColor = Color.White;
            Cursor = Cursors.Hand;
        }

        protected void SetOpen(bool value) { isOpen = value; Invalidate(); }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (Enabled) { Focus(); ShowDropDown(); }
        }

        protected override bool IsInputKey(Keys keyData)
        {
            if (keyData == Keys.Up || keyData == Keys.Down) return true;
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!Enabled) return;
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.F4) { ShowDropDown(); e.Handled = true; }
            else if (e.KeyCode == Keys.Down) { Step(1); e.Handled = true; }
            else if (e.KeyCode == Keys.Up) { Step(-1); e.Handled = true; }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int fh = Font.Height;
            int textTop = Height - 6 - fh;
            var rect = new Rectangle(2, textTop, Math.Max(10, Width - 28), fh);

            TextRenderer.DrawText(g, DisplayText, Font, rect,
                Enabled ? ForeColor : SystemColors.GrayText,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

            if (Enabled)
            {
                int cx = Width - 12, cy = textTop + fh / 2;
                using (var pen = new Pen(Theme.Brown, 1.8f))
                    g.DrawLines(pen, new[] { new Point(cx - 4, cy - 2), new Point(cx, cy + 2), new Point(cx + 4, cy - 2) });
            }

            bool active = Enabled && (Focused || isOpen);
            using (var b = new SolidBrush(active ? Theme.Brown : Theme.Line))
                g.FillRectangle(b, 0, Height - (active ? 2 : 1), Width, active ? 2 : 1);
        }
    }

    // Drop-down list (Gender, Role)
    internal class UnderlineSelect : UnderlineDrop
    {
        private readonly List<string> items = new List<string>();
        private readonly ContextMenuStrip menu = new ContextMenuStrip { ShowImageMargin = false };
        private int selected = -1;

        public UnderlineSelect()
        {
            menu.Closed += (s, e) => SetOpen(false);
        }

        public void SetItems(params string[] list)
        {
            items.Clear();
            items.AddRange(list);
            SelectedIndex = items.Count > 0 ? 0 : -1;
        }

        public int SelectedIndex
        {
            get { return selected; }
            set { selected = value; Invalidate(); }
        }

        public override string Text
        {
            get { return selected >= 0 && selected < items.Count ? items[selected] : ""; }
            set { int i = items.IndexOf(value); if (i >= 0) SelectedIndex = i; }
        }

        protected override string DisplayText { get { return Text; } }

        protected override void Step(int delta)
        {
            int n = selected + delta;
            if (n >= 0 && n < items.Count) SelectedIndex = n;
        }

        protected override void ShowDropDown()
        {
            if (!Enabled || items.Count == 0) return;

            menu.Items.Clear();
            menu.Font = Font;
            menu.MinimumSize = new Size(Width, 0);
            for (int i = 0; i < items.Count; i++)
            {
                int idx = i;
                var mi = new ToolStripMenuItem(items[i]);
                mi.Click += (s, e) => SelectedIndex = idx;
                menu.Items.Add(mi);
            }
            SetOpen(true);
            menu.Show(this, new Point(0, Height));
        }
    }

    // Date field (opens a calendar)
    internal class UnderlineDate : UnderlineDrop
    {
        private DateTime val = new DateTime(1995, 1, 1);

        public DateTime Value
        {
            get { return val; }
            set { val = value; Invalidate(); }
        }

        protected override string DisplayText { get { return val.ToString("yyyy/MM/dd"); } }

        protected override void ShowDropDown()
        {
            if (!Enabled) return;

            var cal = new MonthCalendar { MaxSelectionCount = 1 };
            cal.SetDate(val);

            var host = new ToolStripControlHost(cal)
            {
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                AutoSize = true
            };
            var dd = new ToolStripDropDown { AutoClose = true, Padding = Padding.Empty };
            dd.Items.Add(host);

            cal.DateSelected += (s, e) => { Value = e.Start; dd.Close(); };
            dd.Closed += (s, e) => SetOpen(false);

            SetOpen(true);
            dd.Show(this, new Point(0, Height));
        }
    }
}