using System;
using System.Runtime.InteropServices;

class FixGamma
{
    [DllImport("user32.dll")]
    static extern IntPtr GetDC(IntPtr hWnd);

    [DllImport("user32.dll")]
    static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

    [DllImport("gdi32.dll")]
    static extern bool SetDeviceGammaRamp(IntPtr hDC, byte[] lpRamp);

    [STAThread]
    static int Main()
    {
        // Build a default linear gamma ramp: 3 channels x 256 entries x 2 bytes (WORD)
        byte[] ramp = new byte[3 * 256 * 2];
        for (int ch = 0; ch < 3; ch++)
        {
            for (int i = 0; i < 256; i++)
            {
                ushort value = (ushort)((i << 8) | i);
                int offset = (ch * 256 + i) * 2;
                ramp[offset]     = (byte)(value & 0xFF);
                ramp[offset + 1] = (byte)(value >> 8);
            }
        }

        IntPtr hDC = GetDC(IntPtr.Zero);
        if (hDC == IntPtr.Zero)
        {
            System.Windows.Forms.MessageBox.Show(
                "Failed to get display device context.",
                "after_urt",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Error);
            return 1;
        }

        if (!SetDeviceGammaRamp(hDC, ramp))
        {
            ReleaseDC(IntPtr.Zero, hDC);
            System.Windows.Forms.MessageBox.Show(
                "Failed to set gamma ramp.",
                "after_urt",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Error);
            return 1;
        }

        ReleaseDC(IntPtr.Zero, hDC);
        return 0;
    }
}
