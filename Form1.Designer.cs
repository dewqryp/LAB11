using System.Drawing;
using System.Windows.Forms;

namespace LAB11;

public partial class Form1
{
    private System.ComponentModel.IContainer? components;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1080, 700);
        MinimumSize = new Size(820, 560);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Мои заметки — LAB11";
    }
}
