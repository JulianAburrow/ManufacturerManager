namespace MMUserInterface.Components.Pages.Admin.HelpDocuments;

public partial class Upload
{
    [Inject] public IWebHostEnvironment Env { get; set; } = default!;

    private List<string> HelpCategories = [];

    private HelpDocumentDisplayModel HelpDocumentDisplayModel = new();
    private string FileName = string.Empty;
    private string FileMessage = string.Empty;

    protected override async Task OnInitializedAsync()
    {
        HelpCategories = (await CategoryQueryHandler.GetCategoriesAsync()).Select(c => c.Name).ToList();
        HelpCategories.Insert(0, SharedValues.PleaseSelectText);
        HelpDocumentDisplayModel.Category = SharedValues.PleaseSelectText;
        MainLayout.SetHeaderValue("Upload Help Document");

        _isLoaded = true;
    }

    protected override void OnInitialized()
    {
        MainLayout.SetBreadcrumbs(
        [
            GetHomeBreadcrumbItem(),
            GetHelpDocumentHomeBreadcrumbItem(),
            new BreadcrumbItem("Upload", null, true)
        ]);
    }

    private async Task CreateFileAsync()
    {
        try
        {
            await HelpDocumentService.AddDocument(HelpDocumentDisplayModel.Category, HelpDocumentDisplayModel.HelpFile);
            Snackbar.Add($"File {FileName} successfully saved", Severity.Success);
            NavigationManager.NavigateTo("/helpdocuments/index");
        }
        catch
        {
            Snackbar.Add($"An error occurred uploading {FileName}.", Severity.Error);
        }
    }

    private void UploadFile(IBrowserFile file)
    {
        if (file is null)
        {
            return;
        }
        if (!file.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            FileMessage = "Only PDF files are allowed.";
            return;
        }
        if (!file.Name.Contains(HelpDocumentDisplayModel.Category))
        {
            FileMessage = $"File name must contain the category name. Please select a category first and ensure that the document name contains the category.";
            return;
        }   
        try
        {
            FileMessage = "File successfully uploaded.";
            HelpDocumentDisplayModel.HelpFile = file;
            FileName = file.Name;
            Snackbar.Add($"File {FileName} successfully uploaded", Severity.Success);
        }
        catch
        {
            FileMessage = $"An error occurred uploading {file.Name}. Please try again.";
            Snackbar.Add(FileMessage, Severity.Error);
        }
    }
}