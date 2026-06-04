using System.Drawing.Drawing2D;
using System.ComponentModel;

namespace Project1
{
    internal static class UiTheme
    {
        public static readonly Color Surface = Color.FromArgb(244, 247, 251);
        public static readonly Color Card = Color.White;
        public static readonly Color Primary = Color.FromArgb(36, 48, 66);
        public static readonly Color PrimaryHover = Color.FromArgb(51, 69, 94);
        public static readonly Color Accent = Color.FromArgb(15, 118, 110);
        public static readonly Color AccentHover = Color.FromArgb(13, 148, 136);
        public static readonly Color MutedText = Color.FromArgb(98, 109, 126);
        public static readonly Color Border = Color.FromArgb(222, 228, 236);
        public static readonly Color Danger = Color.FromArgb(185, 28, 28);
        public static readonly Color Sidebar = Color.FromArgb(28, 37, 54);
        public static readonly Color SidebarActive = Color.FromArgb(15, 118, 110);
        public static readonly Color SidebarHover = Color.FromArgb(44, 57, 78);

        private static readonly Dictionary<Control, System.Windows.Forms.Timer> ActiveTimers = new();

        public static void StylePrimaryButton(Button button)
        {
            button.BackColor = Accent;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            AttachHoverTransition(button, Accent, AccentHover);
        }

        public static void StyleSecondaryButton(Button button)
        {
            button.BackColor = Primary;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            AttachHoverTransition(button, Primary, PrimaryHover);
        }

        public static void StyleNavButton(Button button)
        {
            button.BackColor = Sidebar;
            button.ForeColor = Color.FromArgb(230, 235, 242);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(18, 0, 0, 0);
        }

        public static void StyleInput(TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Color.White;
            textBox.ForeColor = Color.FromArgb(31, 41, 55);
            textBox.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        }

        public static void AttachHoverTransition(Control control, Color normal, Color hover)
        {
            control.MouseEnter += (_, _) => TransitionBackColor(control, hover);
            control.MouseLeave += (_, _) => TransitionBackColor(control, normal);
        }

        public static void TransitionBackColor(Control control, Color targetColor, int durationMs = 140)
        {
            if (ActiveTimers.TryGetValue(control, out System.Windows.Forms.Timer? existingTimer))
            {
                existingTimer.Stop();
                existingTimer.Dispose();
                ActiveTimers.Remove(control);
            }

            Color startColor = control.BackColor;
            int totalFrames = Math.Max(1, durationMs / 15);
            int frame = 0;

            System.Windows.Forms.Timer timer = new()
            {
                Interval = 15
            };

            timer.Tick += (_, _) =>
            {
                frame++;
                float progress = Math.Min(1F, frame / (float)totalFrames);
                control.BackColor = Blend(startColor, targetColor, progress);

                if (progress >= 1F)
                {
                    timer.Stop();
                    timer.Dispose();
                    ActiveTimers.Remove(control);
                }
            };

            ActiveTimers[control] = timer;
            timer.Start();
        }

        public static Color Blend(Color start, Color end, float progress)
        {
            progress = Math.Clamp(progress, 0F, 1F);

            int red = (int)(start.R + ((end.R - start.R) * progress));
            int green = (int)(start.G + ((end.G - start.G) * progress));
            int blue = (int)(start.B + ((end.B - start.B) * progress));

            return Color.FromArgb(red, green, blue);
        }
    }

    internal sealed class RoundedPanel : Panel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int BorderRadius { get; set; } = 18;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int BorderSize { get; set; } = 0;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BorderColor { get; set; } = Color.Transparent;

        public RoundedPanel()
        {
            DoubleBuffered = true;
            BackColor = UiTheme.Card;
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            using GraphicsPath path = GetRoundedPath(ClientRectangle, BorderRadius);
            Region = new Region(path);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;

            using GraphicsPath path = GetRoundedPath(rect, BorderRadius);
            using SolidBrush brush = new(BackColor);
            e.Graphics.FillPath(brush, path);

            if (BorderSize > 0)
            {
                using Pen pen = new(BorderColor, BorderSize);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private static GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new();

            if (radius <= 1)
            {
                path.AddRectangle(rect);
                return path;
            }

            int diameter = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
            Rectangle arc = new(rect.Location, new Size(diameter, diameter));

            path.AddArc(arc, 180, 90);
            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}
