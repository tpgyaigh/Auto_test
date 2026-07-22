using Auto_Test.基礎設施;
using Auto_Test.Services;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using static Auto_Test.基礎設施.winapi;
namespace Auto_Test.輔助工具
{
    public static class WindowHelper
    {
        public static IntPtr GetTopLevelParent(IntPtr childHandle)
        {
            if (childHandle == IntPtr.Zero) return IntPtr.Zero;
            IntPtr phwnd = GetParent(childHandle);
            while (GetParent(phwnd) != IntPtr.Zero)
                phwnd = GetParent(phwnd);
            return phwnd == IntPtr.Zero ? childHandle : phwnd;
        }
        public static IntPtr FindTopLevelWindow(string title, string className, int num, ref int pid)
        {
            IntPtr tarhw = FindnumWindow0324(title, className, num, ref pid);
            if (tarhw == IntPtr.Zero) return IntPtr.Zero;
            return GetTopLevelParent(tarhw);
        }
        public static bool BringToFrontSafe(IntPtr hwnd)
        {
            string result = BringToFront(hwnd);
            return !result.Contains(TestResultStrings.Break);
        }
        public static string ConvertPixelToColorString(uint pixel)
        {
            Color color = Color.FromArgb(
                (int)(pixel & 0x000000FF),
                (int)(pixel & 0x0000FF00) >> 8,
                (int)(pixel & 0x00FF0000) >> 16);
            return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        }
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
            public Rectangle ToRectangle()
            {
                return new Rectangle(Left, Top, Right - Left, Bottom - Top);
            }
        }
        public static double ParseWeight(string weightString)
        {
            string numberPart = weightString.Replace("g", "").Replace("+", "").Replace("-", "").Trim();
            if (double.TryParse(numberPart, out double weight))
                return weight;
            return 0;
        }
    }
    public static class RelayHelper
    {
        public static bool IsValidRelay(int relayNumber) => relayNumber != 999;
        public static string GetRelayCommand(int relayNumber, bool disconnect)
        {
            string value = disconnect ? "0" : "1";
            return $"Setoio {relayNumber} {value}";
        }
        public static string GetRelayDescription(bool disconnect) => disconnect ? "斷開" : "閉合";
    }
}
