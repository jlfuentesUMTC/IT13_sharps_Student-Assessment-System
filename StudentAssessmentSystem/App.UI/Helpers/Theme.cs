using System.Drawing;

namespace App.UI.Helpers
{
    public static class Theme
    {
        public static readonly Color Primary = ColorTranslator.FromHtml("#3A6EA5");
        public static readonly Color PrimaryDark = ColorTranslator.FromHtml("#274F7A");
        public static readonly Color PrimaryLight = ColorTranslator.FromHtml("#EAF1FB");
        public static readonly Color Background = ColorTranslator.FromHtml("#F4F7FA");
        public static readonly Color Border = ColorTranslator.FromHtml("#E2E8F0");
        public static readonly Color Text = ColorTranslator.FromHtml("#1F2A37");
        public static readonly Color Muted = ColorTranslator.FromHtml("#6B7280");
        public static readonly Color SuccessText = ColorTranslator.FromHtml("#2E7D4F");
        public static readonly Color SuccessBack = ColorTranslator.FromHtml("#E6F4EA");
        public static readonly Color DangerText = ColorTranslator.FromHtml("#B42318");
        public static readonly Color DangerBack = ColorTranslator.FromHtml("#FDECEC");
        public static readonly Color WarningText = ColorTranslator.FromHtml("#8A5A00");
        public static readonly Color WarningBack = ColorTranslator.FromHtml("#FFF4DB");
        public static readonly Font Base = new Font("Segoe UI", 9F);
        public static readonly Font Small = new Font("Segoe UI", 8F);
        public static readonly Font Bold = new Font("Segoe UI Semibold", 9F);
        public static readonly Font Title = new Font("Segoe UI Semibold", 16F);
        public static readonly Font Big = new Font("Segoe UI Semibold", 20F);
        public static readonly Font Mono = new Font("Consolas", 9F);
    }
}
