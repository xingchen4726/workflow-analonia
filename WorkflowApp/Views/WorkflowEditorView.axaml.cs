using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using WorkflowApp.Models;
using WorkflowApp.ViewModels;

namespace WorkflowApp.Views
{
    /// <summary>
    /// 工作流编辑器视图
    /// </summary>
    /// <remarks>
    /// 负责工作流编辑器的界面显示和用户交互
    /// </remarks>
    public partial class WorkflowEditorView : UserControl
    {
        /// <summary>
        /// 视图模型
        /// </summary>
        private WorkflowEditorViewModel ViewModel => DataContext as WorkflowEditorViewModel;

        /// <summary>
        /// 是否正在拖拽
        /// </summary>
        private bool isDragging = false;

        /// <summary>
        /// 拖拽开始的位置
        /// </summary>
        private Point dragStartPoint;

        /// <summary>
        /// 正在拖拽的节点
        /// </summary>
        private WorkflowNode draggedNode;

        /// <summary>
        /// 上次选中的节点边框
        /// </summary>
        private Border lastSelectedBorder;

        /// <summary>
        /// 默认边框颜色
        /// </summary>
        private static readonly IBrush DefaultBorderBrush = new SolidColorBrush(Color.Parse("#333333"));

        /// <summary>
        /// 选中边框颜色
        /// </summary>
        private static readonly IBrush SelectedBorderBrush = new SolidColorBrush(Colors.DodgerBlue);

        /// <summary>
        /// 默认边框厚度
        /// </summary>
        private static readonly Thickness DefaultBorderThickness = new Thickness(1);

        /// <summary>
        /// 选中边框厚度
        /// </summary>
        private static readonly Thickness SelectedBorderThickness = new Thickness(3);

        /// <summary>
        /// 构造函数
        /// </summary>
        public WorkflowEditorView()
        {
            InitializeComponent();
            // 添加画布事件处理
            WorkflowCanvas.PointerPressed += OnCanvasPointerPressed;
            WorkflowCanvas.PointerMoved += OnCanvasPointerMoved;
            WorkflowCanvas.PointerReleased += OnCanvasPointerReleased;
        }

        /// <summary>
        /// 处理画布鼠标按下事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void OnCanvasPointerPressed(object sender, PointerPressedEventArgs e)
        {
            var position = e.GetPosition(WorkflowCanvas);
            var hitTestResult = WorkflowCanvas.InputHitTest(position) as Control;

            if (hitTestResult != null)
            {
                // 查找被点击的节点
                var node = FindNodeFromElement(hitTestResult);
                if (node != null)
                {
                    // 查找节点的边框控件
                    var nodeBorder = FindNodeBorder(hitTestResult);
                    if (nodeBorder != null)
                    {
                        // 开始拖拽
                        isDragging = true;
                        draggedNode = node;
                        dragStartPoint = position - new Point(node.Position.X, node.Position.Y);
                        ViewModel.SelectedNode = node;

                        // 高亮选中的节点
                        HighlightBorder(nodeBorder);
                        return;
                    }
                }
            }

            // 点击空白区域，取消选中
            ClearHighlight();
            ViewModel.SelectedNode = null;
        }

        /// <summary>
        /// 处理画布鼠标移动事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void OnCanvasPointerMoved(object sender, PointerEventArgs e)
        {
            if (isDragging && draggedNode != null)
            {
                var position = e.GetPosition(WorkflowCanvas);
                // 更新节点位置
                draggedNode.Position = position - dragStartPoint;
            }
        }

        /// <summary>
        /// 处理画布鼠标释放事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void OnCanvasPointerReleased(object sender, PointerReleasedEventArgs e)
        {
            // 结束拖拽
            isDragging = false;
            draggedNode = null;
        }

        /// <summary>
        /// 高亮节点边框
        /// </summary>
        /// <param name="border">节点边框</param>
        private void HighlightBorder(Border border)
        {
            // 取消之前选中节点的高亮
            if (lastSelectedBorder != null && lastSelectedBorder != border)
            {
                lastSelectedBorder.BorderBrush = DefaultBorderBrush;
                lastSelectedBorder.BorderThickness = DefaultBorderThickness;
            }

            // 高亮当前节点
            border.BorderBrush = SelectedBorderBrush;
            border.BorderThickness = SelectedBorderThickness;
            lastSelectedBorder = border;
        }

        /// <summary>
        /// 清除高亮
        /// </summary>
        private void ClearHighlight()
        {
            if (lastSelectedBorder != null)
            {
                lastSelectedBorder.BorderBrush = DefaultBorderBrush;
                lastSelectedBorder.BorderThickness = DefaultBorderThickness;
                lastSelectedBorder = null;
            }
        }

        /// <summary>
        /// 从控件中查找节点
        /// </summary>
        /// <param name="control">控件</param>
        /// <returns>找到的节点，找不到返回 null</returns>
        private WorkflowNode FindNodeFromElement(Control control)
        {
            var current = control;
            while (current != null)
            {
                if (current.DataContext is WorkflowNode node)
                    return node;
                current = current.Parent as Control;
            }
            return null;
        }

        /// <summary>
        /// 从控件中查找节点边框
        /// </summary>
        /// <param name="control">控件</param>
        /// <returns>找到的节点边框，找不到返回 null</returns>
        private Border FindNodeBorder(Control control)
        {
            var current = control;
            Border foundBorder = null;
            
            while (current != null)
            {
                if (current.DataContext is WorkflowNode && current is Border border)
                {
                    foundBorder = border;
                }
                current = current.Parent as Control;
            }
            
            return foundBorder;
        }
    }
}
