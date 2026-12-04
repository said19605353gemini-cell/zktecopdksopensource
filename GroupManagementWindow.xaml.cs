using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace ZkPdksApp
{
    public partial class GroupManagementWindow : Window
    {
        private readonly DatabaseService dbService;
        public ObservableCollection<EmployeeGroup> Groups { get; set; }
        public ObservableCollection<EmploymentTypeModel> EmploymentTypes { get; set; }

        public GroupManagementWindow(DatabaseService db)
        {
            InitializeComponent();
            dbService = db;
            Groups = new ObservableCollection<EmployeeGroup>();
            EmploymentTypes = new ObservableCollection<EmploymentTypeModel>();

            dgGroups.ItemsSource = Groups;
            dgEmploymentTypes.ItemsSource = EmploymentTypes;

            ApplyLocalization();
            LoadData();
        }

        private void ApplyLocalization()
        {
            Title = LocalizationService.Get("GrpWin_Title");
            if (txtHeaderTitle != null) txtHeaderTitle.Text = LocalizationService.Get("GrpWin_Header");
            if (txtHeaderSub != null) txtHeaderSub.Text = LocalizationService.Get("GrpWin_Sub");
            if (txtLeftTitle != null) txtLeftTitle.Text = LocalizationService.Get("GrpWin_LeftTitle");
            if (txtRightTitle != null) txtRightTitle.Text = LocalizationService.Get("GrpWin_RightTitle");

            if (txtNewGroupName != null) MaterialDesignThemes.Wpf.HintAssist.SetHint(txtNewGroupName, LocalizationService.Get("GrpWin_HintGroupName"));
            if (txtNewGroupDesc != null) MaterialDesignThemes.Wpf.HintAssist.SetHint(txtNewGroupDesc, LocalizationService.Get("GrpWin_HintDesc"));
            if (txtNewTypeName != null) MaterialDesignThemes.Wpf.HintAssist.SetHint(txtNewTypeName, LocalizationService.Get("GrpWin_HintTypeName"));
            if (txtNewTypeDesc != null) MaterialDesignThemes.Wpf.HintAssist.SetHint(txtNewTypeDesc, LocalizationService.Get("GrpWin_HintDesc"));

            if (btnAddGroup != null) btnAddGroup.Content = LocalizationService.Get("GrpWin_BtnAddGroup");
            if (btnDeleteGroup != null) btnDeleteGroup.Content = LocalizationService.Get("GrpWin_BtnDelGroup");
            if (btnAddType != null) btnAddType.Content = LocalizationService.Get("GrpWin_BtnAddType");
            if (btnDeleteType != null) btnDeleteType.Content = LocalizationService.Get("GrpWin_BtnDelType");

            if (dgGroups != null && dgGroups.Columns.Count >= 3)
            {
                dgGroups.Columns[0].Header = LocalizationService.Get("Col_Id");
                dgGroups.Columns[1].Header = LocalizationService.Get("GrpCol_GroupName");
                dgGroups.Columns[2].Header = LocalizationService.Get("GrpCol_Desc");
            }
            if (dgEmploymentTypes != null && dgEmploymentTypes.Columns.Count >= 3)
            {
                dgEmploymentTypes.Columns[0].Header = LocalizationService.Get("Col_Id");
                dgEmploymentTypes.Columns[1].Header = LocalizationService.Get("GrpCol_TypeName");
                dgEmploymentTypes.Columns[2].Header = LocalizationService.Get("GrpCol_Desc");
            }
        }

        private void LoadData()
        {
            Groups.Clear();
            foreach (var g in dbService.GetAllGroupDetails())
                Groups.Add(g);

            EmploymentTypes.Clear();
            foreach (var t in dbService.GetAllEmploymentTypeDetails())
                EmploymentTypes.Add(t);
        }

        private void BtnAddGroup_Click(object sender, RoutedEventArgs e)
        {
            string name = txtNewGroupName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(LocalizationService.Get("Msg_GroupNameRequired"), LocalizationService.Get("MsgTitle_Warning"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            dbService.SaveGroup(name, txtNewGroupDesc.Text.Trim());
            txtNewGroupName.Text = "";
            txtNewGroupDesc.Text = "";
            LoadData();
        }

        private void BtnDeleteGroup_Click(object sender, RoutedEventArgs e)
        {
            if (dgGroups.SelectedItem is EmployeeGroup selected)
            {
                if (MessageBox.Show(string.Format(LocalizationService.Get("Msg_GroupDeleteConfirm"), selected.LocalizedName), LocalizationService.Get("MsgTitle_Confirm"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    dbService.DeleteGroup(selected.Id);
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show(LocalizationService.Get("Msg_SelectGroupToDelete"), LocalizationService.Get("MsgTitle_Info"), MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnAddEmploymentType_Click(object sender, RoutedEventArgs e)
        {
            string name = txtNewTypeName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(LocalizationService.Get("Msg_EmploymentTypeNameRequired"), LocalizationService.Get("MsgTitle_Warning"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            dbService.SaveEmploymentType(name, txtNewTypeDesc.Text.Trim());
            txtNewTypeName.Text = "";
            txtNewTypeDesc.Text = "";
            LoadData();
        }

        private void BtnDeleteEmploymentType_Click(object sender, RoutedEventArgs e)
        {
            if (dgEmploymentTypes.SelectedItem is EmploymentTypeModel selected)
            {
                if (MessageBox.Show(string.Format(LocalizationService.Get("Msg_EmploymentTypeDeleteConfirm"), selected.LocalizedName), LocalizationService.Get("MsgTitle_Confirm"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    dbService.DeleteEmploymentType(selected.Id);
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show(LocalizationService.Get("Msg_SelectGroupToDelete"), LocalizationService.Get("MsgTitle_Info"), MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnHelp_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag)
            {
                if (tag == "Groups")
                {
                    HelpInfoWindow.ShowHelp(this, LocalizationService.Get("GrpHelpTitle_Groups"), LocalizationService.Get("GrpHelpDesc_Groups"));
                }
                else
                {
                    HelpInfoWindow.ShowHelp(this, LocalizationService.Get("GrpHelpTitle_Types"), LocalizationService.Get("GrpHelpDesc_Types"));
                }
            }
        }
    }
}
