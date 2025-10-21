using System.Drawing.Text;

namespace projeto.internal interface;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }
    private Button currentButton;
    private Random random;
    private int tempIndex;
    private void button5_Click(object sender, EventArgs e)
    {
        private Color SelectThemeColor()
        {
            int index = random.Next(ThemeColor.ColorList.Count);
            while(tempIndex == index) {
            random.Next(ThemeColor.ColorList.Count);
            }
            tempIndex = index;
            string color = ThemeColor.ColorList[tempIndex];
            return ColorTranslator.FromHtml(color);
        }

        private void 
    }
}
