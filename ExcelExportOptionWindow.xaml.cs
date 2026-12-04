using System.Windows;

namespace ZkPdksApp
{
    public enum ExcelExportMode
    {
        Cancel,
        SingleSheet,
        MultiSheetPerPerson
    }

    public partial class ExcelExportOptionWindow : Window
    {
        public ExcelExportMode SelectedMode { get; private set; } = ExcelExportMode.Cancel;
        public CloudStorageType SelectedCloudStorage { get; private set; } = CloudStorageType.None;

        public ExcelExportOptionWindow()
        {
            InitializeComponent();
            ApplyLocalization();
            CheckCloudAvailability();
        }

        private void ApplyLocalization()
        {
            Title = LocalizationService.Get("ExpOpt_Title");
            if (txtExpHeader != null) txtExpHeader.Text = LocalizationService.Get("ExpOpt_Header");
            if (txtExpSub != null) txtExpSub.Text = LocalizationService.Get("ExpOpt_Sub");
            if (txtStep1Title != null) txtStep1Title.Text = LocalizationService.Get("ExpOpt_Step1");
            if (rbMultiSheet != null) rbMultiSheet.Content = LocalizationService.Get("ExpOpt_MultiSheet");
            if (rbSingleSheet != null) rbSingleSheet.Content = LocalizationService.Get("ExpOpt_SingleSheet");
            if (txtStep2Title != null) txtStep2Title.Text = LocalizationService.Get("ExpOpt_Step2");
            if (rbCloudNone != null) rbCloudNone.Content = LocalizationService.Get("ExpOpt_CloudNone");
            if (rbCloudGoogleDrive != null) rbCloudGoogleDrive.Content = LocalizationService.Get("ExpOpt_CloudGDrive");
            if (rbCloudOneDrive != null) rbCloudOneDrive.Content = LocalizationService.Get("ExpOpt_CloudOneDrive");
            if (txtCloudStatusHint != null) txtCloudStatusHint.Text = LocalizationService.Get("ExpOpt_CloudHint");
            if (txtBtnConfirmExport != null) txtBtnConfirmExport.Text = LocalizationService.Get("ExpOpt_BtnExport");
            if (btnCancelExport != null) btnCancelExport.Content = LocalizationService.Get("ExpOpt_BtnCancel");
        }

        private void CheckCloudAvailability()
        {
            try
            {
                bool gd = CloudStorageService.IsGoogleDriveAvailable;
                bool od = CloudStorageService.IsOneDriveAvailable;

                if (!gd && rbCloudGoogleDrive != null)
                {
                    rbCloudGoogleDrive.ToolTip = LocalizationService.Get("Cloud_NotFoundGoogleDrive");
                }

                if (!od && rbCloudOneDrive != null)
                {
                    rbCloudOneDrive.ToolTip = LocalizationService.Get("Cloud_NotFoundOneDrive");
                }
            }
            catch { }
        }

        private void BtnConfirm_Click(object sender, RoutedEventArgs e)
        {
            SelectedMode = (rbSingleSheet != null && rbSingleSheet.IsChecked == true) 
                ? ExcelExportMode.SingleSheet 
                : ExcelExportMode.MultiSheetPerPerson;

            if (rbCloudGoogleDrive != null && rbCloudGoogleDrive.IsChecked == true)
            {
                SelectedCloudStorage = CloudStorageType.GoogleDrive;
            }
            else if (rbCloudOneDrive != null && rbCloudOneDrive.IsChecked == true)
            {
                SelectedCloudStorage = CloudStorageType.OneDrive;
            }
            else
            {
                SelectedCloudStorage = CloudStorageType.None;
            }

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            SelectedMode = ExcelExportMode.Cancel;
            SelectedCloudStorage = CloudStorageType.None;
            DialogResult = false;
            Close();
        }
    }
}
