using System.Drawing;

namespace App.UI.Helpers
{
    // Define theme.
    public static class Theme
    {
        // Keep the controls and form state.
        public static readonly Color Primary = ColorTranslator.FromHtml("#234E84");
        public static readonly Color PrimaryDark = ColorTranslator.FromHtml("#0F2446");
        public static readonly Color PrimaryLight = ColorTranslator.FromHtml("#E3EBF5");
        public static readonly Color Background = ColorTranslator.FromHtml("#F5F8FC");
        public static readonly Color Border = ColorTranslator.FromHtml("#CCD6E3");
        public static readonly Color Text = ColorTranslator.FromHtml("#0F2135");
        public static readonly Color Muted = ColorTranslator.FromHtml("#596778");
        public static readonly Color Surface = Color.White;
        public static readonly Color SidebarHover = ColorTranslator.FromHtml("#193861");
        public static readonly Color HeaderEnd = ColorTranslator.FromHtml("#225188");
        public static readonly Color Accent = ColorTranslator.FromHtml("#5C92CE");
        public static readonly Color Subtle = ColorTranslator.FromHtml("#EDF3FA");
        public static readonly Color OnNavy = ColorTranslator.FromHtml("#D5E3F4");
        public static readonly Color SuccessText = ColorTranslator.FromHtml("#2E7D4F");
        public static readonly Color SuccessBack = ColorTranslator.FromHtml("#E6F4EA");
        public static readonly Color DangerText = ColorTranslator.FromHtml("#B42318");
        public static readonly Color DangerBack = ColorTranslator.FromHtml("#FDECEC");
        public static readonly Color WarningText = ColorTranslator.FromHtml("#8A5A00");
        public static readonly Color WarningBack = ColorTranslator.FromHtml("#FFF4DB");
        public static readonly Font Base = new Font("Segoe UI", 9F);
        public static readonly Font NavSection = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        public static readonly Font Small = new Font("Segoe UI", 8F);
        public static readonly Font Bold = new Font("Segoe UI Semibold", 9F);
        public static readonly Font Title = new Font("Segoe UI Semibold", 16F);
        public static readonly Font Big = new Font("Segoe UI Semibold", 20F);
        public static readonly Font PageTitle = new Font("Segoe UI", 20F, FontStyle.Bold);
        public static readonly Font CardTitle = new Font("Segoe UI Semibold", 11F);
        public static readonly Font MetricTitle = new Font("Segoe UI Semibold", 9F);
        public static readonly Font MetricValue = new Font("Segoe UI", 22F, FontStyle.Bold);
        public static readonly Font Timer = new Font("Consolas", 16F, FontStyle.Bold);
        public static readonly Font Mono = new Font("Consolas", 9F);
    }
}
