using Infragistics.Win;

namespace ultraCalendarCombo_drawfilter.Filters
{

    /// <summary>
    /// カレンダー上のアクティブ要素にフォーカス枠をカスタム描画するためのフィルタ実装
    /// </summary>
    internal class ActivationObjectDrawFilter : IUIElementDrawFilter
    {
        // フォーカス枠を描くためのペン
        private readonly Pen _theFocusPen;
        // 描画矩形の位置・サイズを調整するオフセット値
        private readonly int _xOffset;
        private readonly int _yOffset;
        private readonly int _wOffset;
        private readonly int _hOffset;

        /// <summary>
        /// コンストラクタ：ペンとオフセット値を受け取る
        /// </summary>
        /// <param name="theFocusPen">フォーカス枠描画用の Pen</param>
        /// <param name="xOffset">X 方向のオフセット（左へプラス、右へマイナス）</param>
        /// <param name="yOffset">Y 方向のオフセット（上へプラス、下へマイナス）</param>
        /// <param name="wOffset">幅のオフセット（大きくプラス／小さくマイナス）</param>
        /// <param name="hOffset">高さのオフセット（大きくプラス／小さくマイナス）</param>
        public ActivationObjectDrawFilter(Pen theFocusPen, int xOffset, int yOffset, int wOffset, int hOffset)
        {
            _theFocusPen = theFocusPen;
            _xOffset = xOffset;
            _yOffset = yOffset;
            _wOffset = wOffset;
            _hOffset = hOffset;
        }

        #region IUIElementDrawFilter Members

        /// <summary>
        /// 各描画フェーズで呼ばれる。ここでは BeforeDrawFocus のときにのみカスタム描画を行う。
        /// </summary>
        /// <param name="drawPhase">現在の描画フェーズ</param>
        /// <param name="drawParams">描画用パラメータ（要素の矩形情報や Graphics）</param>
        /// <returns>
        /// true を返すと既定の描画をスキップしてここで描画完了。
        /// false を返すと既定の描画は続行される。
        /// </returns>
        public bool DrawElement(Infragistics.Win.DrawPhase drawPhase, ref Infragistics.Win.UIElementDrawParams drawParams)
        {
            // カスタムで描画したかどうかを示す
            bool retVal = false;

            // フォーカスを描く直前のフェーズでのみ実行
            if (drawPhase == Infragistics.Win.DrawPhase.BeforeDrawFocus)
            {
                // 元のフル矩形（切り取る前）
                Rectangle regularRect = drawParams.Element.Rect;
                // 実際に描画範囲に合うクリップ矩形
                Rectangle clippedRect = drawParams.Element.ClipRect;
                Rectangle focusRect;

                // クリップ矩形が小さい場合はそちらを優先
                if (clippedRect.Width < regularRect.Width || clippedRect.Height < regularRect.Height)
                    focusRect = clippedRect;
                else
                    focusRect = regularRect;

                // オフセットを加算して最終的なフォーカス枠を調整
                focusRect = new Rectangle(
                    focusRect.X + _xOffset,
                    focusRect.Y + _yOffset,
                    focusRect.Width + _wOffset,
                    focusRect.Height + _hOffset);

                // ペンを使って枠線を描画
                drawParams.Graphics.DrawRectangle(_theFocusPen, focusRect);

                retVal = true;  // 既定描画をスキップ
            }
            return retVal;
        }

        /// <summary>
        /// このフィルタを適用する描画フェーズを返す。
        /// </summary>
        /// <param name="drawParams">未使用（インターフェイス定義）</param>
        /// <returns>DrawPhase.BeforeDrawFocus</returns>
        public DrawPhase GetPhasesToFilter(ref UIElementDrawParams drawParams)
        {
            // フォーカス描画直前のフェーズだけフィルタリング
            return DrawPhase.BeforeDrawFocus;
        }
        #endregion
    }
}
