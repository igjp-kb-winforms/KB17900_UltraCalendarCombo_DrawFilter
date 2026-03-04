using ultraCalendarCombo_drawfilter.Filters;
using System.Drawing.Drawing2D;

namespace ultraCalendarCombo_drawfilter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // フォーカス枠を描画する Pen を生成（明るいピンク・太さ2px・実線）
            var focusPen = new Pen(Color.HotPink, 2f)
            {
                // 線のスタイルを実線（Solid）に設定
                DashStyle = DashStyle.Solid
            };

            // ultraCalendarCombo1 にカスタム DrawFilter を適用
            ultraCalendarCombo1.DrawFilter = new ActivationObjectDrawFilter(
                focusPen,
                1,   // X オフセット
                1,   // Y オフセット
                -3,  // 幅オフセット
                -3   // 高さオフセット
            );

            // ultraCalendarCombo2 は DrawFilter を明示的に null に設定してノーマル動作を保証
            ultraCalendarCombo2.DrawFilter = null;
        }
    }
}
