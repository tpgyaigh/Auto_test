using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace ReadJason
{
    public partial class 節點編輯窗口 : Form
    {
        private LinkedList<節點結構> 節點列表;
        private Dictionary<int, Point> 節點位置 = new Dictionary<int, Point>();
        private Dictionary<string, Point> UI标题位置 = new Dictionary<string, Point>();
        private int 拖拽中的節點ID = -1;
        private int 选中的節點ID = -1;
        private Point 拖拽起點;
        private int 下一個節點ID = 1;

        // 节点相关常量
        private const int 节点宽度 = 120;
        private const int 节点高度 = 20;
        private const int 节点垂直间距 = 15;
        private const int 节点水平间距 = 30;

        // 連線創建相關變數
        private bool 正在創建連線 = false;
        private int 連線起點節點ID = -1;
        private Point 連線起點位置;
        private Point 連線暫時終點;

        // 連線選擇相關變數
        private Tuple<節點結構, 輸出引線> 选中的連線 = null;

        // 畫布拖動相關變數
        private Point 畫布偏移 = Point.Empty;
        private bool 正在拖動畫布 = false;
        private Point 畫布拖動起點;
        private 引線方向 起點方向;
        private 引線方向 終點方向;

        // 保存后的结果
        public List<SaveFile> 保存结果 { get; private set; }
        public 節點編輯窗口()
        {
            InitializeComponent();
            節點列表 = new LinkedList<節點結構>();
        }

        public 節點編輯窗口(LinkedList<節點結構> existingNodes)
        {
            InitializeComponent();
            節點列表 = existingNodes;
            初始化節點位置();
        }

        private void 初始化節點位置()
        {
            计算节点位置(節點列表, 節點位置);
        }

        private void 计算节点位置(LinkedList<節點結構> 节点列表, Dictionary<int, Point> 节点位置)
        {
            // 处理StepOver、Delay、JumpToStep类型节点的UI标题
            // 使其与上一个节点的UI标题相同
            節點結構 上一个节点 = null;
            foreach (var 节点 in 节点列表)
            {
                JobType 动作类型 = 节点.動作類型;
                if (动作类型 == JobType.StepOver || 动作类型 == JobType.Delay || 动作类型 == JobType.JumpToStep)
                {
                    if (上一个节点 != null)
                    {
                        // 设置为上一个节点的UI标题
                        节点.UI標題 = 上一个节点.UI標題;
                    }
                }
                上一个节点 = 节点;
            }

            // 分离复位标识为true的节点和非复位节点
            List<節點結構> 复位节点 = new List<節點結構>();
            List<節點結構> 非复位节点 = new List<節點結構>();

            foreach (var 节点 in 节点列表)
            {
                bool 是复位节点 = (节点.當前動作 != null && 节点.當前動作.bz步驟信息 != null && 节点.當前動作.bz步驟信息.fw復位標識);
                if (是复位节点)
                {
                    复位节点.Add(节点);
                }
                else
                {
                    非复位节点.Add(节点);
                }

                // 更新下一个节点ID
                if (节点.節點ID >= 下一個節點ID)
                {
                    下一個節點ID = 节点.節點ID + 1;
                }
            }

            // 计算非复位节点位置：按UI标题分组，相同UI标题的节点排在一列
            Dictionary<string, List<int>> UI标题到节点ID列表 = new Dictionary<string, List<int>>();
            List<string> UI标题顺序 = new List<string>();

            // 按LinkedList顺序收集非复位节点，按UI标题分组
            foreach (var 节点 in 非复位节点)
            {
                string ui标题 = 节点.UI標題 ?? "無";
                if (!UI标题到节点ID列表.ContainsKey(ui标题))
                {
                    UI标题到节点ID列表[ui标题] = new List<int>();
                    UI标题顺序.Add(ui标题);
                }
                UI标题到节点ID列表[ui标题].Add(节点.節點ID);
            }

            // 清空UI标题位置字典
            UI标题位置.Clear();

            // 为每个UI标题分配一列，计算非复位节点位置
            int x = 50;
            foreach (string ui标题 in UI标题顺序)
            {
                int y = 110; // 调整节点起始位置，避免与标签重叠
                foreach (int 节点ID in UI标题到节点ID列表[ui标题])
                {
                    节点位置[节点ID] = new Point(x, y);
                    y += 节点高度 + 节点垂直间距; // 节点高度 + 间距
                }
                // 记录UI标题标签位置（在列的上方）
                UI标题位置[ui标题] = new Point(x, 20);
                x += 节点宽度 + 节点水平间距; // 节点宽度 + 间距
            }

            // 处理复位节点：放到最右面一列
            if (复位节点.Count > 0)
            {
                string 复位列标题 = "復位步驟";
                int y = 110; // 调整节点起始位置，避免与标签重叠
                foreach (var 节点 in 复位节点)
                {
                    节点位置[节点.節點ID] = new Point(x, y);
                    y += 节点高度 + 节点垂直间距; // 节点高度 + 间距
                }
                // 记录复位列标题位置
                UI标题位置[复位列标题] = new Point(x, 20);
            }
        }

        private void 節點編輯窗口_Load(object sender, EventArgs e)
        {
            繪製節點();
        }

        private void 繪製節點()
        {
            panelCanvas.Refresh();
        }

        private void panelCanvas_Paint(object sender, PaintEventArgs e)
        {
            // 保存原始的Graphics狀態
            GraphicsState 狀態 = e.Graphics.Save();

            // 應用偏移（不再使用缩放）
            e.Graphics.TranslateTransform(畫布偏移.X, 畫布偏移.Y);

            // 繪製UI標題標籤
            foreach (var kvp in UI标题位置)
            {
                string ui标题 = kvp.Key;
                Point 位置 = kvp.Value;

                // 繪製標籤背景
                Rectangle 標籤矩形 = new Rectangle(位置.X, 位置.Y, 节点宽度, 80);
                e.Graphics.FillRectangle(Brushes.LightGray, 標籤矩形);
                e.Graphics.DrawRectangle(Pens.DarkGray, 標籤矩形);

                // 繪製標籤文字
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                e.Graphics.DrawString(ui标题, this.Font, Brushes.Black, 標籤矩形, sf);
            }

            // 繪製節點
            foreach (var 節點 in 節點列表)
            {
                if (節點位置.ContainsKey(節點.節點ID))
                {
                    Point 位置 = 節點位置[節點.節點ID];

                    // 绘制节点ID（在节点左侧外部）
                    StringFormat idSF = new StringFormat();
                    idSF.Alignment = StringAlignment.Far;
                    idSF.LineAlignment = StringAlignment.Center;
                    Point id位置 = new Point(位置.X - 2, 位置.Y + 节点高度 / 2);
                    e.Graphics.DrawString(節點.節點ID.ToString(), this.Font, Brushes.Red, id位置, idSF);

                    // 判断是否为JudgeTestResult类型，如果是则绘制菱形
                    bool 是菱形 = (節點.動作類型 == JobType.JudgeTestResult);

                    // 判断是否为StepOver类型，如果是则绘制倒三角形
                    bool 是倒三角 = (節點.動作類型 == JobType.StepOver);

                    // 判断是否为复位标识，如果是则绘制椭圆
                    bool 是椭圆 = (節點.當前動作 != null && 節點.當前動作.bz步驟信息 != null && 節點.當前動作.bz步驟信息.fw復位標識);

                    if (是菱形)
                    {
                        // 绘制菱形
                        Point 中心 = new Point(位置.X + 节点宽度 / 2, 位置.Y + 节点高度 / 2);
                        Point[] 菱形點 = new Point[]
                        {
                            new Point(中心.X, 位置.Y),
                            new Point(位置.X + 节点宽度, 中心.Y),
                            new Point(中心.X, 位置.Y + 节点高度),
                            new Point(位置.X, 中心.Y)
                        };

                        // 绘制菱形（选中状态用不同颜色）
                        if (節點.節點ID == 选中的節點ID)
                        {
                            e.Graphics.FillPolygon(Brushes.LightGreen, 菱形點);
                            e.Graphics.DrawPolygon(Pens.Red, 菱形點);
                        }
                        else
                        {
                            e.Graphics.FillPolygon(Brushes.LightBlue, 菱形點);
                            e.Graphics.DrawPolygon(Pens.Black, 菱形點);
                        }
                    }
                    else if (是倒三角)
                    {
                        // 绘制倒三角形
                        Point[] 倒三角點 = new Point[]
                        {
                            new Point(位置.X, 位置.Y),
                            new Point(位置.X + 节点宽度, 位置.Y),
                            new Point(位置.X + 节点宽度 / 2, 位置.Y + 节点高度)
                        };

                        // 绘制倒三角形（选中状态用不同颜色）
                        if (節點.節點ID == 选中的節點ID)
                        {
                            e.Graphics.FillPolygon(Brushes.LightGreen, 倒三角點);
                            e.Graphics.DrawPolygon(Pens.Red, 倒三角點);
                        }
                        else
                        {
                            e.Graphics.FillPolygon(Brushes.LightPink, 倒三角點);
                            e.Graphics.DrawPolygon(Pens.Purple, 倒三角點);
                        }
                    }
                    else if (是椭圆)
                    {
                        // 绘制椭圆
                        Rectangle 椭圆矩形 = new Rectangle(位置.X, 位置.Y, 节点宽度, 节点高度);

                        // 绘制椭圆（选中状态用不同颜色）
                        if (節點.節點ID == 选中的節點ID)
                        {
                            e.Graphics.FillEllipse(Brushes.LightGreen, 椭圆矩形);
                            e.Graphics.DrawEllipse(Pens.Red, 椭圆矩形);
                        }
                        else
                        {
                            e.Graphics.FillEllipse(Brushes.LightYellow, 椭圆矩形);
                            e.Graphics.DrawEllipse(Pens.Orange, 椭圆矩形);
                        }
                    }
                    else
                    {
                        // 绘制矩形
                        Rectangle 矩形 = new Rectangle(位置.X, 位置.Y, 节点宽度, 节点高度);

                        // 繪製節點矩形（选中状态用不同颜色）
                        if (節點.節點ID == 选中的節點ID)
                        {
                            e.Graphics.FillRectangle(Brushes.LightGreen, 矩形);
                            e.Graphics.DrawRectangle(Pens.Red, 矩形);
                        }
                        else
                        {
                            e.Graphics.FillRectangle(Brushes.LightBlue, 矩形);
                            e.Graphics.DrawRectangle(Pens.Black, 矩形);
                        }
                    }

                    // 繪製節點標題
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    e.Graphics.DrawString(節點.節點內容, this.Font, Brushes.Black, new Rectangle(位置.X, 位置.Y, 节点宽度, 节点高度), sf);
                }
            }
            // 繪製連接線
            foreach (var 節點 in 節點列表)
            {
                if (節點.輸出引線們 != null)
                {
                    foreach (var 引線 in 節點.輸出引線們)
                    {
                        if (節點位置.ContainsKey(節點.節點ID) && 節點位置.ContainsKey(引線.輸出到哪個節點ID))
                        {
                            Point 起點 = 節點位置[節點.節點ID];
                            Point 終點 = 節點位置[引線.輸出到哪個節點ID];

                            // 根據自身引線出發方向和目標引線方向計算連線的起點和終點
                            Point 線段起點 = 起點;
                            Point 線段終點 = 終點;

                            // 根據自身引線出發方向計算起點
                            switch (引線.自身引線出發方向)
                            {
                                case 引線方向.右:
                                    線段起點 = new Point(起點.X + 节点宽度, 起點.Y + 节点高度 / 2);
                                    break;
                                case 引線方向.左:
                                    線段起點 = new Point(起點.X, 起點.Y + 节点高度 / 2);
                                    break;
                                case 引線方向.上:
                                    線段起點 = new Point(起點.X + 节点宽度 / 2, 起點.Y);
                                    break;
                                case 引線方向.下:
                                    線段起點 = new Point(起點.X + 节点宽度 / 2, 起點.Y + 节点高度);
                                    break;
                            }

                            // 根據輸出到的引線方向計算終點
                            switch (引線.輸出到的引線方向)
                            {
                                case 引線方向.右:
                                    線段終點 = new Point(終點.X + 节点宽度, 終點.Y + 节点高度 / 2);
                                    break;
                                case 引線方向.左:
                                    線段終點 = new Point(終點.X, 終點.Y + 节点高度 / 2);
                                    break;
                                case 引線方向.上:
                                    線段終點 = new Point(終點.X + 节点宽度 / 2, 終點.Y);
                                    break;
                                case 引線方向.下:
                                    線段終點 = new Point(終點.X + 节点宽度 / 2, 終點.Y + 节点高度);
                                    break;
                            }

                            // 計算貝塞爾曲線控制點
                            Point 控制點1 = 計算控制點1(線段起點, 引線.自身引線出發方向);
                            Point 控制點2 = 計算控制點2(線段終點, 引線.輸出到的引線方向);

                            // 檢查是否為選中的連線
                            bool 是否選中 = (选中的連線 != null && 选中的連線.Item1 == 節點 && 选中的連線.Item2 == 引線);

                            // 繪製貝塞爾曲線連線
                            if (是否選中)
                            {
                                using (Pen 選中畫筆 = new Pen(Color.Red, 3))
                                {
                                    e.Graphics.DrawBezier(選中畫筆, 線段起點, 控制點1, 控制點2, 線段終點);
                                }
                            }
                            else
                            {
                                e.Graphics.DrawBezier(Pens.Black, 線段起點, 控制點1, 控制點2, 線段終點);
                            }

                            // 繪製箭頭
                            繪製箭頭(e.Graphics, 控制點2, 線段終點, 是否選中);

                            // 检查是否为复判连线，如果是则绘制文字
                            if (引線.自身引線出發方向 == 引線方向.左 && 引線.輸出到的引線方向 == 引線方向.左 && 節點.動作類型 == JobType.JudgeTestResult && 節點.當前動作 != null && 節點.當前動作.bz步驟信息 != null && 節點.當前動作.bz步驟信息.cf重複次數 > 0)
                            {
                                // 计算文字位置（连线中间）
                                Point 文字位置 = new Point(
                                    (線段起點.X + 線段終點.X) / 2,
                                    (線段起點.Y + 線段終點.Y) / 2 - 15 // 向上偏移15像素，避免与连线重叠
                                );

                                // 绘制文字
                                string 文字 = "复判" + 節點.當前動作.bz步驟信息.cf重複次數 + "次";
                                StringFormat sf = new StringFormat();
                                sf.Alignment = StringAlignment.Center;
                                sf.LineAlignment = StringAlignment.Center;

                                // 使用半透明背景，确保文字清晰可见
                                SizeF 文字大小 = e.Graphics.MeasureString(文字, this.Font);
                                RectangleF 文字矩形 = new RectangleF(
                                    文字位置.X - 文字大小.Width / 2 - 5,
                                    文字位置.Y - 文字大小.Height / 2 - 2,
                                    文字大小.Width + 10,
                                    文字大小.Height + 4
                                );
                                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(200, Color.White)), 文字矩形);
                                e.Graphics.DrawRectangle(Pens.LightGray, Rectangle.Round(文字矩形));
                                e.Graphics.DrawString(文字, this.Font, Brushes.Black, 文字位置, sf);
                            }
                            // 检查是否为不良後跳轉连线，如果是则绘制文字
                            if (引線.自身引線出發方向 == 引線方向.右 && 引線.輸出到的引線方向 == 引線方向.右 && 節點.動作類型 == JobType.JudgeTestResult && 節點.當前動作 != null && 節點.當前動作.bz步驟信息 != null && 節點.當前動作.bz步驟信息.ngNG后下一步 != 999)
                            {
                                // 计算文字位置（连线中间）
                                Point 文字位置 = new Point(
                                    (線段起點.X + 線段終點.X) / 2,
                                    (線段起點.Y + 線段終點.Y) / 2 - 15 // 向上偏移15像素，避免与连线重叠
                                );

                                // 绘制文字
                                string 文字 = "NG跳轉";
                                StringFormat sf = new StringFormat();
                                sf.Alignment = StringAlignment.Center;
                                sf.LineAlignment = StringAlignment.Center;

                                // 使用半透明背景，确保文字清晰可见
                                SizeF 文字大小 = e.Graphics.MeasureString(文字, this.Font);
                                RectangleF 文字矩形 = new RectangleF(
                                    文字位置.X - 文字大小.Width / 2 - 5,
                                    文字位置.Y - 文字大小.Height / 2 - 2,
                                    文字大小.Width + 10,
                                    文字大小.Height + 4
                                );
                                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(200, Color.White)), 文字矩形);
                                e.Graphics.DrawRectangle(Pens.LightGray, Rectangle.Round(文字矩形));
                                e.Graphics.DrawString(文字, this.Font, Brushes.Black, 文字位置, sf);
                            }
                            // 检查是否为強制跳轉连线，如果是则绘制文字
                            if (引線.自身引線出發方向 == 引線方向.下 && 引線.輸出到的引線方向 == 引線方向.右 && 節點.動作類型 == JobType.JumpToStep)
                            {
                                // 计算文字位置（连线中间）
                                Point 文字位置 = new Point(
                                    (線段起點.X + 線段終點.X) / 2,
                                    (線段起點.Y + 線段終點.Y) / 2 - 15 // 向上偏移15像素，避免与连线重叠
                                );

                                // 绘制文字
                                string 文字 = "強行跳轉";
                                StringFormat sf = new StringFormat();
                                sf.Alignment = StringAlignment.Center;
                                sf.LineAlignment = StringAlignment.Center;

                                // 使用半透明背景，确保文字清晰可见
                                SizeF 文字大小 = e.Graphics.MeasureString(文字, this.Font);
                                RectangleF 文字矩形 = new RectangleF(
                                    文字位置.X - 文字大小.Width / 2 - 5,
                                    文字位置.Y - 文字大小.Height / 2 - 2,
                                    文字大小.Width + 10,
                                    文字大小.Height + 4
                                );
                                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(200, Color.White)), 文字矩形);
                                e.Graphics.DrawRectangle(Pens.LightGray, Rectangle.Round(文字矩形));
                                e.Graphics.DrawString(文字, this.Font, Brushes.Black, 文字位置, sf);
                            }
                        }
                    }
                }
            }

            // 繪製臨時連線（正在創建的連線）
            if (正在創建連線)
            {
                // 計算貝塞爾曲線控制點
                Point 控制點1 = 計算控制點1(連線起點位置, 起點方向);
                Point 控制點2 = 計算控制點2(連線暫時終點, 引線方向.左);

                // 繪製貝塞爾曲線臨時連線
                e.Graphics.DrawBezier(Pens.Red, 連線起點位置, 控制點1, 控制點2, 連線暫時終點);
                // 繪製臨時連線的箭頭
                繪製臨時箭頭(e.Graphics, 控制點2, 連線暫時終點);
            }

            // 恢復原始的Graphics狀態
            e.Graphics.Restore(狀態);


        }

        private void panelCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            // 只处理左键和Ctrl+左键，右键不处理拖拽
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            // 转换鼠标坐标到画布坐标
            Point 画布坐标 = 转换到画布坐标(e.Location);

            // 檢查是否按下了Ctrl鍵，準備創建連線
            if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
            {
                // 檢查是否點擊了節點
                foreach (var 節點 in 節點列表)
                {
                    if (節點位置.ContainsKey(節點.節點ID))
                    {
                        Point 位置 = 節點位置[節點.節點ID];
                        Rectangle 矩形 = new Rectangle(位置.X, 位置.Y, 节点宽度, 节点高度);
                        if (矩形.Contains(画布坐标))
                        {
                            // 計算節點的四個連線位置
                            Point 左邊位置 = new Point(位置.X, 位置.Y + 节点高度 / 2);
                            Point 右邊位置 = new Point(位置.X + 节点宽度, 位置.Y + 节点高度 / 2);
                            Point 頂部位置 = new Point(位置.X + 节点宽度 / 2, 位置.Y);
                            Point 底部位置 = new Point(位置.X + 节点宽度 / 2, 位置.Y + 节点高度);

                            // 檢查鼠標位置是否在四個連線位置的20像素範圍內
                            if (Math.Abs(画布坐标.X - 左邊位置.X) <= 20 && Math.Abs(画布坐标.Y - 左邊位置.Y) <= 20)
                            {
                                連線起點位置 = 左邊位置;
                                起點方向 = 引線方向.左;
                            }
                            else if (Math.Abs(画布坐标.X - 右邊位置.X) <= 20 && Math.Abs(画布坐标.Y - 右邊位置.Y) <= 20)
                            {
                                連線起點位置 = 右邊位置;
                                起點方向 = 引線方向.右;
                            }
                            else if (Math.Abs(画布坐标.X - 頂部位置.X) <= 20 && Math.Abs(画布坐标.Y - 頂部位置.Y) <= 20)
                            {
                                連線起點位置 = 頂部位置;
                                起點方向 = 引線方向.上;
                            }
                            else if (Math.Abs(画布坐标.X - 底部位置.X) <= 20 && Math.Abs(画布坐标.Y - 底部位置.Y) <= 20)
                            {
                                連線起點位置 = 底部位置;
                                起點方向 = 引線方向.下;
                            }
                            else
                            {
                                // 如果不在範圍內，使用默認的右邊位置
                                連線起點位置 = 右邊位置;
                            }

                            正在創建連線 = true;
                            連線起點節點ID = 節點.節點ID;
                            連線暫時終點 = 画布坐标;
                            panelCanvas.Invalidate();
                            return;
                        }
                    }
                }
            }
            else
            {
                // 普通拖拽節點
                foreach (var 節點 in 節點列表)
                {
                    if (節點位置.ContainsKey(節點.節點ID))
                    {
                        Point 位置 = 節點位置[節點.節點ID];
                        Rectangle 矩形 = new Rectangle(位置.X, 位置.Y, 节点宽度, 节点高度);
                        if (矩形.Contains(画布坐标))
                        {
                            拖拽中的節點ID = 節點.節點ID;
                            选中的節點ID = 節點.節點ID;
                            拖拽起點 = 画布坐标;
                            选中的連線 = null; // 点击节点时清除连线选中状态
                            繪製節點();
                            break;
                        }
                    }
                }

                // 如果没有点击到任何节点，检测是否点击了连线
                if (拖拽中的節點ID == -1)
                {
                    // 检测是否点击了连线
                    选中的連線 = 檢測連線點擊(画布坐标);
                    if (选中的連線 != null)
                    {
                        // 点击了连线，选中该连线
                        繪製節點();
                    }
                    else
                    {
                        // 没有点击连线，开始拖动画布
                        正在拖動畫布 = true;
                        畫布拖動起點 = e.Location;
                        繪製節點();
                    }
                }
            }
        }

        private Point 转换到画布坐标(Point 屏幕坐标)
        {
            // 只减去画布偏移，不再除以缩放比例
            return new Point(
                屏幕坐标.X - 畫布偏移.X,
                屏幕坐标.Y - 畫布偏移.Y
            );
        }

        private void panelCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (正在創建連線)
            {
                連線暫時終點 = 转换到画布坐标(e.Location);
                panelCanvas.Invalidate();
            }
            else if (正在拖動畫布)
            {
                // 拖动画布
                int 偏移X = e.Location.X - 畫布拖動起點.X;
                int 偏移Y = e.Location.Y - 畫布拖動起點.Y;

                畫布偏移 = new Point(畫布偏移.X + 偏移X, 畫布偏移.Y + 偏移Y);
                畫布拖動起點 = e.Location;
                panelCanvas.Invalidate();
            }
            else if (拖拽中的節點ID != -1)
            {
                // 转换鼠标坐标到画布坐标
                Point 画布坐标 = 转换到画布坐标(e.Location);

                // 計算新位置
                int 偏移X = 画布坐标.X - 拖拽起點.X;
                int 偏移Y = 画布坐标.Y - 拖拽起點.Y;

                if (節點位置.ContainsKey(拖拽中的節點ID))
                {
                    Point 舊位置 = 節點位置[拖拽中的節點ID];
                    Point 新位置 = new Point(舊位置.X + 偏移X, 舊位置.Y + 偏移Y);

                    // 確保節點不超出畫布
                    新位置.X = Math.Max(0, 新位置.X);
                    新位置.Y = Math.Max(0, 新位置.Y);

                    節點位置[拖拽中的節點ID] = 新位置;
                    拖拽起點 = 画布坐标;
                    繪製節點();


                }
            }
        }

        // 右鍵菜單選中的節點ID
        private int 右鍵菜單選中的節點ID = -1;

        private void panelCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (正在創建連線)
            {
                // 转换鼠标坐标到画布坐标
                Point 画布坐标 = 转换到画布坐标(e.Location);

                // 檢查是否點擊了另一個節點
                int 連線終點節點ID = -1;
                Point 連線終點位置 = Point.Empty;
                bool 終點在連線位置 = false;

                foreach (var 節點 in 節點列表)
                {
                    if (節點.節點ID != 連線起點節點ID && 節點位置.ContainsKey(節點.節點ID))
                    {
                        Point 位置 = 節點位置[節點.節點ID];
                        Rectangle 矩形 = new Rectangle(位置.X, 位置.Y, 节点宽度, 节点高度);

                        if (矩形.Contains(画布坐标))
                        {
                            // 計算節點的四個連線位置
                            Point 左邊位置 = new Point(位置.X, 位置.Y + 节点高度 / 2);
                            Point 右邊位置 = new Point(位置.X + 节点宽度, 位置.Y + 节点高度 / 2);
                            Point 頂部位置 = new Point(位置.X + 节点宽度 / 2, 位置.Y);
                            Point 底部位置 = new Point(位置.X + 节点宽度 / 2, 位置.Y + 节点高度);

                            // 檢查鼠標位置是否在四個連線位置的20像素範圍內
                            if (Math.Abs(画布坐标.X - 左邊位置.X) <= 20 && Math.Abs(画布坐标.Y - 左邊位置.Y) <= 20)
                            {
                                連線終點位置 = 左邊位置;
                                終點在連線位置 = true;
                                終點方向 = 引線方向.左;
                            }
                            else if (Math.Abs(画布坐标.X - 右邊位置.X) <= 20 && Math.Abs(画布坐标.Y - 右邊位置.Y) <= 20)
                            {
                                連線終點位置 = 右邊位置;
                                終點在連線位置 = true;
                                終點方向 = 引線方向.右;
                            }
                            else if (Math.Abs(画布坐标.X - 頂部位置.X) <= 20 && Math.Abs(画布坐标.Y - 頂部位置.Y) <= 20)
                            {
                                連線終點位置 = 頂部位置;
                                終點在連線位置 = true;
                                終點方向 = 引線方向.上;
                            }
                            else if (Math.Abs(画布坐标.X - 底部位置.X) <= 20 && Math.Abs(画布坐标.Y - 底部位置.Y) <= 20)
                            {
                                連線終點位置 = 底部位置;
                                終點在連線位置 = true;
                                終點方向 = 引線方向.下;
                            }

                            if (終點在連線位置)
                            {
                                連線終點節點ID = 節點.節點ID;
                                break;
                            }
                        }
                    }
                }

                // 如果找到了終點節點，創建連線
                if (連線終點節點ID != -1)
                {
                    // 找到起點節點
                    var 起點節點 = 節點列表.FirstOrDefault(n => n.節點ID == 連線起點節點ID);
                    if (起點節點 != null)
                    {





                        // 檢查是否已經存在相同的連線
                        bool 連線已存在 = false;
                        if (起點節點.輸出引線們 != null)
                        {
                            連線已存在 = 起點節點.輸出引線們.Any(yx => yx.輸出到哪個節點ID == 連線終點節點ID && yx.自身引線出發方向 == 起點方向);
                        }
                        else
                        {
                            起點節點.輸出引線們 = new List<輸出引線>();
                        }

                        if (!連線已存在)
                        {
                            輸出引線 新引線 = new 輸出引線
                            {
                                輸出到哪個節點ID = 連線終點節點ID,
                                自身引線出發方向 = 起點方向,
                                輸出到的引線方向 = 終點方向
                            };
                            起點節點.輸出引線們.Add(新引線);
                        }
                    }
                }

                // 結束連線創建
                正在創建連線 = false;
                連線起點節點ID = -1;
                panelCanvas.Invalidate();
            }
            else if (正在拖動畫布)
            {
                // 結束畫布拖動
                正在拖動畫布 = false;
            }
            else if (e.Button == MouseButtons.Right)
            {
                // 转换鼠标坐标到画布坐标
                Point 画布坐标 = 转换到画布坐标(e.Location);

                // 重置右键菜单状态
                右鍵菜單選中的節點ID = -1;
                选中的連線 = null;
                拖拽中的節點ID = -1; // 右键点击时重置拖拽状态

                // 檢查是否點擊了節點
                foreach (var 節點 in 節點列表)
                {
                    if (節點位置.ContainsKey(節點.節點ID))
                    {
                        Point 位置 = 節點位置[節點.節點ID];
                        Rectangle 矩形 = new Rectangle(位置.X, 位置.Y, 节点宽度, 节点高度);
                        if (矩形.Contains(画布坐标))
                        {
                            右鍵菜單選中的節點ID = 節點.節點ID;
                            选中的節點ID = 節點.節點ID; // 右键点击时选中节点
                            选中的連線 = null; // 清除连线选中状态
                            break;
                        }
                    }
                }

                // 如果沒有點擊節點，檢查是否點擊了連線
                if (右鍵菜單選中的節點ID == -1)
                {
                    选中的連線 = 檢測連線點擊(画布坐标);
                    选中的節點ID = -1; // 点击连线时清除节点选中状态
                }

                // 重绘画布以显示选中效果
                panelCanvas.Invalidate();

                // 設置菜單項可見性
                // 这里需要添加菜单控件的可见性设置
            }
            else
            {
                拖拽中的節點ID = -1;
            }
        }

        private Tuple<節點結構, 輸出引線> 檢測連線點擊(Point 鼠标位置)
        {
            foreach (var 節點 in 節點列表)
            {
                if (節點.輸出引線們 != null)
                {
                    foreach (var 引線 in 節點.輸出引線們)
                    {
                        if (節點位置.ContainsKey(節點.節點ID) && 節點位置.ContainsKey(引線.輸出到哪個節點ID))
                        {
                            Point 起點 = 節點位置[節點.節點ID];
                            Point 終點 = 節點位置[引線.輸出到哪個節點ID];

                            // 根據自身引線出發方向和目標引線方向計算連線的起點和終點
                            Point 線段起點 = 起點;
                            Point 線段終點 = 終點;

                            // 根據自身引線出發方向計算起點
                            switch (引線.自身引線出發方向)
                            {
                                case 引線方向.右:
                                    線段起點 = new Point(起點.X + 节点宽度, 起點.Y + 节点高度 / 2);
                                    break;
                                case 引線方向.左:
                                    線段起點 = new Point(起點.X, 起點.Y + 节点高度 / 2);
                                    break;
                                case 引線方向.上:
                                    線段起點 = new Point(起點.X + 节点宽度 / 2, 起點.Y);
                                    break;
                                case 引線方向.下:
                                    線段起點 = new Point(起點.X + 节点宽度 / 2, 起點.Y + 节点高度);
                                    break;
                            }

                            // 根據輸出到的引線方向計算終點
                            switch (引線.輸出到的引線方向)
                            {
                                case 引線方向.右:
                                    線段終點 = new Point(終點.X + 节点宽度, 終點.Y + 节点高度 / 2);
                                    break;
                                case 引線方向.左:
                                    線段終點 = new Point(終點.X, 終點.Y + 节点高度 / 2);
                                    break;
                                case 引線方向.上:
                                    線段終點 = new Point(終點.X + 节点宽度 / 2, 終點.Y);
                                    break;
                                case 引線方向.下:
                                    線段終點 = new Point(終點.X + 节点宽度 / 2, 終點.Y + 节点高度);
                                    break;
                            }

                            // 計算貝塞爾曲線控制點
                            Point 控制點1 = 計算控制點1(線段起點, 引線.自身引線出發方向);
                            Point 控制點2 = 計算控制點2(線段終點, 引線.輸出到的引線方向);

                            // 檢查鼠标是否點擊了貝塞爾曲線
                            if (IsPointOnBezierCurve(鼠标位置, 線段起點, 控制點1, 控制點2, 線段終點, 5))
                            {
                                return new Tuple<節點結構, 輸出引線>(節點, 引線);
                            }
                        }
                    }
                }
            }
            return null;
        }

        private bool IsPointOnBezierCurve(Point 点, Point p0, Point p1, Point p2, Point p3, float 容差)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddBezier(p0, p1, p2, p3);
                using (Pen pen = new Pen(Color.Black, 容差 * 2))
                {
                    return path.IsOutlineVisible(点, pen);
                }
            }
        }



        private void 新增節點()
        {
            // 弹出新增节点对话框
            // 这里需要实现新增节点对话框
        }

        public LinkedList<節點結構> GetNodes()
        {
            return 節點列表;
        }

        public Dictionary<int, Point> GetNodePositions()
        {
            return 節點位置;
        }

        private void deleteConnectionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (选中的連線 != null)
            {
                // 從節點的輸出引線列表中刪除連線
                选中的連線.Item1.輸出引線們.Remove(选中的連線.Item2);
                选中的連線 = null;
                繪製節點();
            }
        }
        private void AddNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            新增節點();
        }
        private void reorderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 重置平移
            畫布偏移 = Point.Empty;

            // 重新排列所有节点
            重新排列所有节点(-1);
            繪製節點();
        }

        private Point 計算控制點1(Point 起點, 引線方向 方向)
        {
            int 偏移量 = 50;
            switch (方向)
            {
                case 引線方向.右:
                    return new Point(起點.X + 偏移量, 起點.Y);
                case 引線方向.左:
                    return new Point(起點.X - 偏移量, 起點.Y);
                case 引線方向.上:
                    return new Point(起點.X, 起點.Y - 偏移量);
                case 引線方向.下:
                    return new Point(起點.X, 起點.Y + 偏移量);
                default:
                    return new Point(起點.X + 偏移量, 起點.Y);
            }
        }

        private Point 計算控制點2(Point 終點, 引線方向 方向)
        {
            int 偏移量 = 50;
            switch (方向)
            {
                case 引線方向.右:
                    return new Point(終點.X + 偏移量, 終點.Y);
                case 引線方向.左:
                    return new Point(終點.X - 偏移量, 終點.Y);
                case 引線方向.上:
                    return new Point(終點.X, 終點.Y - 偏移量 - 10);
                case 引線方向.下:
                    return new Point(終點.X, 終點.Y + 偏移量);
                default:
                    return new Point(終點.X - 偏移量, 終點.Y);
            }
        }

        private void 繪製箭頭(Graphics g, Point 線段起點, Point 線段終點, bool 是否選中 = false)
        {
            // 計算箭頭角度
            double 角度 = Math.Atan2(線段終點.Y - 線段起點.Y, 線段終點.X - 線段起點.X);

            // 箭頭大小
            int 箭頭大小 = 10;

            // 計算箭頭兩個頂點
            Point 箭頭頂點1 = new Point(
                (int)(線段終點.X - 箭頭大小 * Math.Cos(角度 - Math.PI / 6)),
                (int)(線段終點.Y - 箭頭大小 * Math.Sin(角度 - Math.PI / 6))
            );

            Point 箭頭頂點2 = new Point(
                (int)(線段終點.X - 箭頭大小 * Math.Cos(角度 + Math.PI / 6)),
                (int)(線段終點.Y - 箭頭大小 * Math.Sin(角度 + Math.PI / 6))
            );

            // 繪製箭頭
            Brush 畫刷 = 是否選中 ? Brushes.Red : Brushes.Black;
            g.FillPolygon(畫刷, new Point[] { 線段終點, 箭頭頂點1, 箭頭頂點2 });
        }

        private void 繪製臨時箭頭(Graphics g, Point 線段起點, Point 線段終點)
        {
            // 計算箭頭角度
            double 角度 = Math.Atan2(線段終點.Y - 線段起點.Y, 線段終點.X - 線段起點.X);

            // 箭頭大小
            int 箭頭大小 = 10;

            // 計算箭頭兩個頂點
            Point 箭頭頂點1 = new Point(
                (int)(線段終點.X - 箭頭大小 * Math.Cos(角度 - Math.PI / 6)),
                (int)(線段終點.Y - 箭頭大小 * Math.Sin(角度 - Math.PI / 6))
            );

            Point 箭頭頂點2 = new Point(
                (int)(線段終點.X - 箭頭大小 * Math.Cos(角度 + Math.PI / 6)),
                (int)(線段終點.Y - 箭頭大小 * Math.Sin(角度 + Math.PI / 6))
            );

            // 繪製臨時箭頭（使用紅色）
            g.FillPolygon(Brushes.Red, new Point[] { 線段終點, 箭頭頂點1, 箭頭頂點2 });
        }



        private void editNodeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (右鍵菜單選中的節點ID != -1)
            {
                var 節點 = 節點列表.FirstOrDefault(n => n.節點ID == 右鍵菜單選中的節點ID);
                if (節點 != null)
                {
                    // 創建編輯對話框
                    // 这里需要实现节点编辑对话框
                }
            }
        }

        private void 重新排列所有节点(int 新节点ID)
        {
            // 重新排列节点逻辑
        }

        #region Windows Form Designer generated code

        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelCanvas = new System.Windows.Forms.Panel();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.AddNewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editNodeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.insertBeforeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.insertAfterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteNodeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.deleteConnectionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.reorderToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveExitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelCanvas
            // 
            this.panelCanvas.ContextMenuStrip = this.contextMenuStrip1;
            this.panelCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCanvas.Location = new System.Drawing.Point(0, 0);
            this.panelCanvas.Name = "panelCanvas";
            this.panelCanvas.Size = new System.Drawing.Size(800, 600);
            this.panelCanvas.TabIndex = 0;
            this.panelCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCanvas_Paint);
            this.panelCanvas.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelCanvas_MouseDown);
            this.panelCanvas.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelCanvas_MouseMove);
            this.panelCanvas.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panelCanvas_MouseUp);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AddNewToolStripMenuItem,
            this.editNodeToolStripMenuItem,
            this.insertBeforeToolStripMenuItem,
            this.insertAfterToolStripMenuItem,
            this.deleteNodeToolStripMenuItem,
            this.toolStripSeparator1,
            this.deleteConnectionToolStripMenuItem,
            this.toolStripSeparator2,
            this.reorderToolStripMenuItem,
            this.saveExitToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(153, 224);
            // 
            // AddNewToolStripMenuItem
            // 
            this.AddNewToolStripMenuItem.Name = "AddNewToolStripMenuItem";
            this.AddNewToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.AddNewToolStripMenuItem.Text = "新增節點";
            this.AddNewToolStripMenuItem.Click += new System.EventHandler(this.AddNewToolStripMenuItem_Click);
            // 
            // editNodeToolStripMenuItem
            // 
            this.editNodeToolStripMenuItem.Name = "editNodeToolStripMenuItem";
            this.editNodeToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.editNodeToolStripMenuItem.Text = "編輯節點";
            this.editNodeToolStripMenuItem.Click += new System.EventHandler(this.editNodeToolStripMenuItem_Click);
            // 
            // insertBeforeToolStripMenuItem
            // 
            this.insertBeforeToolStripMenuItem.Name = "insertBeforeToolStripMenuItem";
            this.insertBeforeToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.insertBeforeToolStripMenuItem.Text = "在前面插入";
            // 
            // insertAfterToolStripMenuItem
            // 
            this.insertAfterToolStripMenuItem.Name = "insertAfterToolStripMenuItem";
            this.insertAfterToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.insertAfterToolStripMenuItem.Text = "在後面插入";
            // 
            // deleteNodeToolStripMenuItem
            // 
            this.deleteNodeToolStripMenuItem.Name = "deleteNodeToolStripMenuItem";
            this.deleteNodeToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.deleteNodeToolStripMenuItem.Text = "刪除節點";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(149, 6);
            // 
            // deleteConnectionToolStripMenuItem
            // 
            this.deleteConnectionToolStripMenuItem.Name = "deleteConnectionToolStripMenuItem";
            this.deleteConnectionToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.deleteConnectionToolStripMenuItem.Text = "刪除連線";
            this.deleteConnectionToolStripMenuItem.Click += new System.EventHandler(this.deleteConnectionToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(149, 6);
            // 
            // reorderToolStripMenuItem
            // 
            this.reorderToolStripMenuItem.Name = "reorderToolStripMenuItem";
            this.reorderToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.reorderToolStripMenuItem.Text = "重新排列";
            this.reorderToolStripMenuItem.Click += new System.EventHandler(this.reorderToolStripMenuItem_Click);
            // 
            // saveExitToolStripMenuItem
            // 
            this.saveExitToolStripMenuItem.Name = "saveExitToolStripMenuItem";
            this.saveExitToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.saveExitToolStripMenuItem.Text = "保存退出";
            // 
            // 節點編輯窗口
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.panelCanvas);
            this.Name = "節點編輯窗口";
            this.Text = "節點編輯窗口";
            this.Load += new System.EventHandler(this.節點編輯窗口_Load);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panelCanvas;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem AddNewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editNodeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem insertBeforeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem insertAfterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteNodeToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem deleteConnectionToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem reorderToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveExitToolStripMenuItem;

        #endregion
    }
}