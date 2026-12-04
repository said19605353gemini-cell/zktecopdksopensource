using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MaterialDesignThemes.Wpf;

namespace ZkPdksApp
{
    public partial class EmployeeWindow : Window
    {
        private readonly DatabaseService dbService;
        private readonly ZkService zkService;
        public ObservableCollection<Employee> Employees { get; set; }
        public ObservableCollection<Employee> PagedEmployees { get; set; }
        private List<Employee> allEmployeesList = new List<Employee>();
        private List<string> rawGroupNames = new List<string>();
        private bool isLoaded = false;
        private int pageSize = 50;
        private int currentPage = 1;

        public EmployeeWindow(DatabaseService db, ZkService zk)
        {
            Employees = new ObservableCollection<Employee>();
            PagedEmployees = new ObservableCollection<Employee>();
            InitializeComponent();
            dbService = db;
            zkService = zk;
            dgEmployees.ItemsSource = PagedEmployees;

            ApplyLocalization();
            LoadShifts();
            LoadGroups();

            cbStatus.SelectedIndex = 0;
            cbListStatusFilter.SelectedIndex = 0;
            isLoaded = true;

            LoadEmployees();
        }

        private void ApplyLocalization()
        {
            Title = LocalizationService.Get("EmpWin_Title");
            txtCardTitle.Text = LocalizationService.Get("EmpWin_CardTitle");
            btnAutoSyncLogs.Content = LocalizationService.Get("EmpWin_BtnAutoSync");
            btnFetchDevice.Content = LocalizationService.Get("EmpWin_BtnFetchDevice");
            btnClearForm.Content = LocalizationService.Get("EmpWin_BtnClear");
            btnSaveEmp.Content = LocalizationService.Get("EmpWin_BtnSave");
            btnDeleteEmp.Content = LocalizationService.Get("EmpWin_BtnDelete");
            btnClearListFilters.Content = LocalizationService.Get("BtnClearFilters");
            txtEmpListTitle.Text = LocalizationService.Get("EmpWin_ListTitle");

            HintAssist.SetHint(txtBadge, LocalizationService.Get("EmpWin_HintBadge"));
            HintAssist.SetHint(txtName, LocalizationService.Get("EmpWin_HintName"));
            HintAssist.SetHint(txtTcNo, LocalizationService.Get("EmpWin_HintTc"));
            HintAssist.SetHint(txtCard, LocalizationService.Get("EmpWin_HintCard"));
            HintAssist.SetHint(txtPhone, LocalizationService.Get("EmpWin_HintPhone"));
            HintAssist.SetHint(txtCompanyPhone, LocalizationService.Get("EmpWin_HintCompPhone"));
            HintAssist.SetHint(cbStatus, LocalizationService.Get("EmpWin_HintStatus"));
            HintAssist.SetHint(cbEmploymentType, LocalizationService.Get("EmpWin_HintEmpType"));

            HintAssist.SetHint(txtCompany, LocalizationService.Get("EmpWin_HintCompany"));
            HintAssist.SetHint(txtBranch, LocalizationService.Get("EmpWin_HintBranch"));
            HintAssist.SetHint(txtDept, LocalizationService.Get("EmpWin_HintDept"));
            HintAssist.SetHint(txtUnit, LocalizationService.Get("EmpWin_HintUnit"));
            HintAssist.SetHint(txtTitle, LocalizationService.Get("EmpWin_HintTitle"));
            HintAssist.SetHint(cbGroup, LocalizationService.Get("EmpWin_HintGroup"));
            HintAssist.SetHint(cbShifts, LocalizationService.Get("EmpWin_HintShift"));
            HintAssist.SetHint(dpHireDate, LocalizationService.Get("EmpWin_HintHireDate"));
            HintAssist.SetHint(dpLeaveDate, LocalizationService.Get("EmpWin_HintLeaveDate"));

            HintAssist.SetHint(txtSearchName, LocalizationService.Get("EmpWin_SearchNameHint"));
            HintAssist.SetHint(txtSearchTc, LocalizationService.Get("EmpWin_SearchTcHint"));

            cbiStatusActive.Content = LocalizationService.Get("EmpStatus_Active");
            cbiStatusPassive.Content = LocalizationService.Get("EmpStatus_Passive");
            cbiStatusOnLeave.Content = LocalizationService.Get("EmpStatus_OnLeave");

            cbiFilterAllStatuses.Content = LocalizationService.Get("EmpWin_AllStatuses");
            cbiFilterActive.Content = LocalizationService.Get("EmpStatus_Active");
            cbiFilterPassive.Content = LocalizationService.Get("EmpStatus_Passive");
            cbiFilterOnLeave.Content = LocalizationService.Get("EmpStatus_OnLeave");

            colEmpId.Header = LocalizationService.Get("Col_Id");
            colEmpName.Header = LocalizationService.Get("Col_Name");
            colEmpTc.Header = LocalizationService.Get("Col_Tc");
            colEmpGroup.Header = LocalizationService.Get("Col_Group");
            colEmpType.Header = LocalizationService.Get("Col_Type");
            colEmpStatus.Header = LocalizationService.Get("Col_Status");
            colEmpHireDate.Header = LocalizationService.Get("Col_HireDate");
            colEmpLeaveDate.Header = LocalizationService.Get("Col_LeaveDate");
            colEmpCompany.Header = LocalizationService.Get("EmpWin_HintCompany");
            colEmpBranch.Header = LocalizationService.Get("EmpWin_HintBranch");
            colEmpDept.Header = LocalizationService.Get("Col_Dept");
            colEmpUnit.Header = LocalizationService.Get("EmpWin_HintUnit");
            colEmpTitle.Header = LocalizationService.Get("Col_Title");
            colEmpCard.Header = LocalizationService.Get("Excel_ColCardNo");
            colEmpPhone.Header = LocalizationService.Get("Col_Phone");
            colEmpCompPhone.Header = LocalizationService.Get("Col_CompanyPhone");

            lblPageSize.Text = LocalizationService.Get("PageSizeLabel");
            btnFirstPage.ToolTip = LocalizationService.Get("Tip_FirstPage");
            btnPrevPage.ToolTip = LocalizationService.Get("Tip_PrevPage");
            btnNextPage.ToolTip = LocalizationService.Get("Tip_NextPage");
            btnLastPage.ToolTip = LocalizationService.Get("Tip_LastPage");

            UpdateHelpButtonTooltips(this);
        }

        private void UpdateHelpButtonTooltips(DependencyObject node)
        {
            if (node == null) return;
            if (node is Button btn && btn.Tag is string tag)
            {
                var (title, _, _) = ResolveHelpTexts(tag);
                if (!string.IsNullOrWhiteSpace(title))
                {
                    btn.ToolTip = title;
                }
            }

            foreach (var child in LogicalTreeHelper.GetChildren(node).OfType<DependencyObject>())
            {
                UpdateHelpButtonTooltips(child);
            }
        }

        private void LoadGroups()
        {
            rawGroupNames = dbService.GetAllGroupNames() ?? new List<string>();
            var displayGroups = rawGroupNames
                .Select(g => LocalizationService.TranslateGroupName(g))
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            cbGroup.ItemsSource = displayGroups;
            if (displayGroups.Count > 0)
            {
                cbGroup.SelectedIndex = 0;
            }

            if (cbListGroupFilter != null)
            {
                bool prevLoaded = isLoaded;
                isLoaded = false;
                var filterGroups = new List<string> { LocalizationService.Get("FilterAllGroups") };
                filterGroups.AddRange(displayGroups);
                cbListGroupFilter.ItemsSource = filterGroups;
                cbListGroupFilter.SelectedIndex = 0;
                isLoaded = prevLoaded;
            }

            var rawTypes = dbService.GetAllEmploymentTypes() ?? new List<string>();
            var displayTypes = rawTypes
                .Select(t => LocalizationService.TranslateEmploymentType(t))
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            cbEmploymentType.ItemsSource = displayTypes;
            if (displayTypes.Count > 0)
            {
                cbEmploymentType.SelectedIndex = 0;
            }
        }

        private void LoadShifts()
        {
            var shifts = dbService.GetAllShifts();
            cbShifts.ItemsSource = shifts;
            if (shifts.Count > 0)
            {
                cbShifts.SelectedIndex = 0;
            }
        }

        private void LoadEmployees()
        {
            allEmployeesList = dbService.GetAllEmployees() ?? new List<Employee>();
            ApplyListFilters();
        }

        private void ApplyListFilters()
        {
            if (!isLoaded || Employees == null || allEmployeesList == null) return;

            Employees.Clear();

            string searchName = txtSearchName != null ? txtSearchName.Text.Trim().ToLowerInvariant() : "";
            string searchTc = txtSearchTc != null ? txtSearchTc.Text.Trim().ToLowerInvariant() : "";
            int groupFilterIdx = cbListGroupFilter != null ? cbListGroupFilter.SelectedIndex : 0;
            string groupCanonical = groupFilterIdx > 0 && cbListGroupFilter.SelectedItem != null
                ? LocalizationService.CanonicalGroupName(cbListGroupFilter.SelectedItem.ToString())
                : "";
            int statusFilterIdx = cbListStatusFilter != null ? cbListStatusFilter.SelectedIndex : 0;

            var filtered = allEmployeesList.Where(emp =>
            {
                if (!string.IsNullOrEmpty(searchName))
                {
                    bool matchRawName = (emp.Name ?? "").ToLowerInvariant().Contains(searchName);
                    bool matchLocName = (emp.LocalizedName ?? "").ToLowerInvariant().Contains(searchName);
                    bool matchId = (emp.Badgenumber ?? "").ToLowerInvariant().Contains(searchName);
                    if (!matchRawName && !matchLocName && !matchId) return false;
                }

                if (!string.IsNullOrEmpty(searchTc))
                {
                    bool matchTc = (emp.TcNo ?? "").ToLowerInvariant().Contains(searchTc);
                    if (!matchTc) return false;
                }

                if (groupFilterIdx > 0 && !string.IsNullOrEmpty(groupCanonical))
                {
                    string empGroupCanonical = LocalizationService.CanonicalGroupName(emp.GroupName);
                    if (!string.Equals(empGroupCanonical, groupCanonical, StringComparison.OrdinalIgnoreCase))
                        return false;
                }

                if (statusFilterIdx > 0)
                {
                    int empStatusIdx = LocalizationService.StatusIndexFromCanonical(emp.Status) + 1; // 1=Aktif, 2=Pasif, 3=İzinli
                    if (empStatusIdx != statusFilterIdx) return false;
                }

                return true;
            }).ToList();

            foreach (var item in filtered)
            {
                Employees.Add(item);
            }

            if (txtEmployeeCount != null)
            {
                txtEmployeeCount.Text = $"({Employees.Count} / {allEmployeesList.Count} {LocalizationService.Get("Unit_Person")})";
            }

            currentPage = 1;
            UpdatePagination();
        }

        private void TxtSearchFilter_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyListFilters();
        }

        private void CbListFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyListFilters();
        }

        private void BtnClearListFilters_Click(object sender, RoutedEventArgs e)
        {
            isLoaded = false;
            txtSearchName.Clear();
            txtSearchTc.Clear();
            if (cbListGroupFilter.Items.Count > 0) cbListGroupFilter.SelectedIndex = 0;
            if (cbListStatusFilter.Items.Count > 0) cbListStatusFilter.SelectedIndex = 0;
            isLoaded = true;
            ApplyListFilters();
        }

        private void BtnAutoSyncLogs_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int added = dbService.AutoSyncMissingEmployeesFromLogs();
                LoadGroups();
                LoadEmployees();
                if (added > 0)
                {
                    MessageBox.Show(
                        string.Format(LocalizationService.Get("EmpMsg_AutoSyncAdded"), added),
                        LocalizationService.Get("MsgTitle_Success"),
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(
                        LocalizationService.Get("EmpMsg_AutoSyncNone"),
                        LocalizationService.Get("MsgTitle_Info"),
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(LocalizationService.Get("Msg_GenericError"), ex.Message),
                    LocalizationService.Get("MsgTitle_Error"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string id = txtBadge.Text.Trim();
            string name = txtName.Text.Trim();

            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    LocalizationService.Get("Msg_EmpFieldsRequired"),
                    LocalizationService.Get("MsgTitle_Warning"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            string status = LocalizationService.CanonicalEmployeeStatusFromIndex(cbStatus.SelectedIndex);
            string rawEmpType = !string.IsNullOrWhiteSpace(cbEmploymentType.Text)
                ? cbEmploymentType.Text.Trim()
                : (cbEmploymentType.SelectedItem?.ToString() ?? "");
            string empType = LocalizationService.CanonicalEmploymentType(rawEmpType);
            int shiftId = cbShifts.SelectedValue != null ? Convert.ToInt32(cbShifts.SelectedValue) : 1;

            string rawGroup = !string.IsNullOrWhiteSpace(cbGroup.Text)
                ? cbGroup.Text.Trim()
                : (cbGroup.SelectedItem?.ToString() ?? "");
            string grp = LocalizationService.CanonicalGroupName(rawGroup);

            var emp = new Employee
            {
                Badgenumber = id,
                Name = name,
                GroupName = grp,
                EmploymentType = empType,
                TcNo = txtTcNo.Text.Trim(),
                CardNo = txtCard.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                CompanyPhone = txtCompanyPhone.Text.Trim(),
                Company = txtCompany.Text.Trim(),
                Branch = txtBranch.Text.Trim(),
                Department = txtDept.Text.Trim(),
                Unit = txtUnit.Text.Trim(),
                Title = txtTitle.Text.Trim(),
                Status = status,
                HireDate = dpHireDate.SelectedDate?.ToString("yyyy-MM-dd") ?? "",
                LeaveDate = dpLeaveDate.SelectedDate?.ToString("yyyy-MM-dd") ?? "",
                ShiftId = shiftId
            };

            dbService.SaveEmployee(emp);
            dbService.SaveGroup(grp);
            LoadGroups();
            LoadEmployees();
            BtnClear_Click(null, null);
            MessageBox.Show(
                LocalizationService.Get("Msg_EmpSavedSuccess"),
                LocalizationService.Get("MsgTitle_Info"),
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgEmployees.SelectedItem is Employee selected)
            {
                if (MessageBox.Show(
                    string.Format(LocalizationService.Get("Msg_EmpDeleteConfirm"), selected.LocalizedName),
                    LocalizationService.Get("MsgTitle_DeleteConfirm"),
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    dbService.DeleteEmployee(selected.Badgenumber);
                    LoadEmployees();
                    BtnClear_Click(null, null);
                }
            }
            else
            {
                MessageBox.Show(
                    LocalizationService.Get("Msg_SelectEmpToDelete"),
                    LocalizationService.Get("MsgTitle_Warning"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private void BtnFetchFromDevice_Click(object sender, RoutedEventArgs e)
        {
            if (!zkService.IsConnected)
            {
                MessageBox.Show(
                    LocalizationService.Get("Msg_DeviceNotConnected"),
                    LocalizationService.Get("MsgTitle_Warning"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            int count = 0;
            try
            {
                zkService.GetAllUserInfo((badge, name, card) =>
                {
                    var emp = new Employee
                    {
                        Badgenumber = badge,
                        Name = string.IsNullOrWhiteSpace(name) ? $"Personel {badge}" : name,
                        CardNo = card,
                        Status = "Aktif",
                        ShiftId = 1
                    };
                    dbService.SaveEmployee(emp);
                    count++;
                });

                LoadGroups();
                LoadEmployees();
                MessageBox.Show(
                    string.Format(LocalizationService.Get("Msg_EmpsFetchedSuccess"), count),
                    LocalizationService.Get("MsgTitle_Success"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(LocalizationService.Get("Msg_GenericError"), ex.Message),
                    LocalizationService.Get("MsgTitle_Error"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void DgEmployees_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgEmployees.SelectedItem is Employee selected)
            {
                txtBadge.Text = selected.Badgenumber;
                txtName.Text = selected.Name;
                txtTcNo.Text = selected.TcNo;
                txtCard.Text = selected.CardNo;
                txtPhone.Text = selected.Phone;
                txtCompanyPhone.Text = selected.CompanyPhone;
                txtCompany.Text = selected.Company;
                txtBranch.Text = selected.Branch;
                txtDept.Text = selected.Department;
                txtUnit.Text = selected.Unit;
                txtTitle.Text = selected.Title;
                cbGroup.Text = LocalizationService.TranslateGroupName(selected.GroupName ?? "Genel");
                cbEmploymentType.Text = LocalizationService.TranslateEmploymentType(selected.EmploymentType ?? "Kadrolu");
                cbShifts.SelectedValue = selected.ShiftId;

                if (!string.IsNullOrEmpty(selected.HireDate) &&
                    DateTime.TryParse(selected.HireDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime hd))
                    dpHireDate.SelectedDate = hd;
                else if (!string.IsNullOrEmpty(selected.HireDate) && DateTime.TryParse(selected.HireDate, out hd))
                    dpHireDate.SelectedDate = hd;
                else
                    dpHireDate.SelectedDate = null;

                if (!string.IsNullOrEmpty(selected.LeaveDate) &&
                    DateTime.TryParse(selected.LeaveDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime ld))
                    dpLeaveDate.SelectedDate = ld;
                else if (!string.IsNullOrEmpty(selected.LeaveDate) && DateTime.TryParse(selected.LeaveDate, out ld))
                    dpLeaveDate.SelectedDate = ld;
                else
                    dpLeaveDate.SelectedDate = null;

                cbStatus.SelectedIndex = LocalizationService.StatusIndexFromCanonical(selected.Status);
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            txtBadge.Clear();
            txtName.Clear();
            txtTcNo.Clear();
            txtCard.Clear();
            txtPhone.Clear();
            txtCompanyPhone.Clear();
            txtCompany.Clear();
            txtBranch.Clear();
            txtDept.Clear();
            txtUnit.Clear();
            txtTitle.Clear();
            cbStatus.SelectedIndex = 0;
            if (cbEmploymentType.Items.Count > 0) cbEmploymentType.SelectedIndex = 0;
            if (cbGroup.Items.Count > 0) cbGroup.SelectedIndex = 0;
            dpHireDate.SelectedDate = null;
            dpLeaveDate.SelectedDate = null;
            if (cbShifts.Items.Count > 0) cbShifts.SelectedIndex = 0;
            dgEmployees.SelectedItem = null;
        }

        private (string Title, string Desc, string Tip) ResolveHelpTexts(string tag)
        {
            if (tag == "ClearFilters")
            {
                return (
                    LocalizationService.Get("HelpTitle_ClearFilters"),
                    LocalizationService.Get("HelpDesc_ClearFilters"),
                    ""
                );
            }

            string titleKey = $"EmpHelp_{tag}_T";
            string descKey = $"EmpHelp_{tag}_D";
            string title = LocalizationService.Get(titleKey);
            string desc = LocalizationService.Get(descKey);
            if (title == titleKey) title = LocalizationService.Get("HelpDialog_Title");
            if (desc == descKey) desc = "";
            return (title, desc, "");
        }

        private void BtnHelp_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag)
            {
                var (title, desc, tip) = ResolveHelpTexts(tag);
                HelpInfoWindow.ShowHelp(this, title, desc, tip);
            }
        }

        #region SAYFALAMA (PAGINATION)
        private void UpdatePagination()
        {
            try
            {
                int total = Employees?.Count ?? 0;
                int size = pageSize > 0 ? pageSize : 50;
                int totalPages = Math.Max(1, (int)Math.Ceiling((double)total / size));
                if (currentPage < 1) currentPage = 1;
                if (currentPage > totalPages) currentPage = totalPages;

                PagedEmployees.Clear();
                if (Employees != null && total > 0)
                {
                    var pageItems = Employees.Skip((currentPage - 1) * size).Take(size);
                    foreach (var item in pageItems)
                    {
                        PagedEmployees.Add(item);
                    }
                }

                if (lblPageInfo != null)
                {
                    lblPageInfo.Text = string.Format(LocalizationService.Get("PageInfoEmpFormat"), total, currentPage, totalPages);
                }

                if (btnFirstPage != null) btnFirstPage.IsEnabled = currentPage > 1;
                if (btnPrevPage != null) btnPrevPage.IsEnabled = currentPage > 1;
                if (btnNextPage != null) btnNextPage.IsEnabled = currentPage < totalPages;
                if (btnLastPage != null) btnLastPage.IsEnabled = currentPage < totalPages;

                RenderPageButtons(spPageButtons, totalPages, currentPage, (targetPage) =>
                {
                    currentPage = targetPage;
                    UpdatePagination();
                });
            }
            catch (Exception ex)
            {
                Logger.LogException("EmployeeWindow.UpdatePagination", ex);
            }
        }

        private void TxtPageSize_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) ApplyPageSize();
        }

        private void TxtPageSize_LostFocus(object sender, RoutedEventArgs e)
        {
            ApplyPageSize();
        }

        private void ApplyPageSize()
        {
            if (int.TryParse(txtPageSize?.Text?.Trim(), out int newSize) && newSize > 0)
            {
                pageSize = newSize;
                currentPage = 1;
                UpdatePagination();
            }
            else
            {
                if (txtPageSize != null) txtPageSize.Text = pageSize.ToString();
            }
        }

        private void BtnFirstPage_Click(object sender, RoutedEventArgs e)
        {
            currentPage = 1;
            UpdatePagination();
        }

        private void BtnPrevPage_Click(object sender, RoutedEventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                UpdatePagination();
            }
        }

        private void BtnNextPage_Click(object sender, RoutedEventArgs e)
        {
            int total = Employees?.Count ?? 0;
            int totalPages = Math.Max(1, (int)Math.Ceiling((double)total / pageSize));
            if (currentPage < totalPages)
            {
                currentPage++;
                UpdatePagination();
            }
        }

        private void BtnLastPage_Click(object sender, RoutedEventArgs e)
        {
            int total = Employees?.Count ?? 0;
            int totalPages = Math.Max(1, (int)Math.Ceiling((double)total / pageSize));
            currentPage = totalPages;
            UpdatePagination();
        }

        private void RenderPageButtons(StackPanel panel, int totalPages, int curPage, Action<int> onSelect)
        {
            if (panel == null) return;
            panel.Children.Clear();
            if (totalPages <= 1) return;

            int start = Math.Max(1, curPage - 2);
            int end = Math.Min(totalPages, curPage + 2);

            if (start > 1)
            {
                panel.Children.Add(CreatePageBtn(1, curPage == 1, onSelect));
                if (start > 2)
                {
                    panel.Children.Add(new TextBlock { Text = "...", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 4, 0), Foreground = Brushes.Gray });
                }
            }

            for (int p = start; p <= end; p++)
            {
                panel.Children.Add(CreatePageBtn(p, p == curPage, onSelect));
            }

            if (end < totalPages)
            {
                if (end < totalPages - 1)
                {
                    panel.Children.Add(new TextBlock { Text = "...", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 4, 0), Foreground = Brushes.Gray });
                }
                panel.Children.Add(CreatePageBtn(totalPages, curPage == totalPages, onSelect));
            }
        }

        private Button CreatePageBtn(int pageNum, bool isCurrent, Action<int> onSelect)
        {
            var converter = new BrushConverter();
            var btn = new Button
            {
                Content = pageNum.ToString(),
                Height = 28,
                MinWidth = 32,
                Margin = new Thickness(2, 0, 2, 0),
                Padding = new Thickness(6, 0, 6, 0),
                FontWeight = isCurrent ? FontWeights.Bold : FontWeights.Normal,
                Background = isCurrent ? (Brush)converter.ConvertFromString("#2563EB") : Brushes.White,
                Foreground = isCurrent ? Brushes.White : (Brush)converter.ConvertFromString("#1E293B"),
                BorderBrush = (Brush)converter.ConvertFromString(isCurrent ? "#1D4ED8" : "#CBD5E1"),
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand
            };
            btn.Click += (s, e) => onSelect(pageNum);
            return btn;
        }
        #endregion
    }
}
