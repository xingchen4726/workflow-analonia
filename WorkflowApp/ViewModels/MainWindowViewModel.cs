namespace WorkflowApp.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public string Greeting { get; } = "工作流编辑器";

    public WorkflowEditorViewModel WorkflowEditorViewModel { get; } = new WorkflowEditorViewModel();
}
