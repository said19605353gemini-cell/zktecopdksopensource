using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace ZkPdksApp
{
    public partial class ShiftScheduleWindow : Window
    {
        private readonly DatabaseService dbService;
        public ObservableCollection<EmployeeShiftSchedule> Schedules { get; set; }
        private int selectedId = 0;

        public ShiftScheduleWindow(DatabaseService db)
        {
            InitializeComponent();
            dbService = db;
            Schedules = new ObservableCollection<EmployeeShiftSchedule>();
            dgSchedules.ItemsSource = Schedules;

            ApplyLocalization();
            LoadData();
        }

        private void ApplyLocalization()
        {
            Title = LocalizationService.Get("SchWin_Title");
            if (txtHeaderTitle != null) txtHeaderTitle.Text = LocalizationService.Get("SchWin_Header");
            if (txtHeaderSub != null) txtHeaderSub.Text = LocalizationService.Get("SchWin_Sub");
            if (txtFormTitle != null) txtFormTitle.Text = LocalizationService.Get("SchWin_FormTitle");
            if (lblEmp != null) lblEmp.Text = LocalizationService.Get("SchWin_LblEmp");
            if (lblShift != null) lblShift.Text = LocalizationService.Get("SchWin_LblShift");
            if (lblStart != null) lblStart.Text = LocalizationService.Get("SchWin_LblStart");
            if (lblEnd != null) lblEnd.Text = LocalizationService.Get("SchWin_LblEnd");
            if (txtDesc != null) MaterialDesignThemes.Wpf.HintAssist.SetHint(txtDesc, LocalizationService.Get("SchWin_HintDesc"));
            if (btnClear != null) btnClear.Content = LocalizationService.Get("EmpWin_BtnClear");
            if (btnDelete != null) btnDelete.Content = LocalizationService.Get("EmpWin_BtnDelete");
            if (btnSave != null) btnSave.Content = LocalizationService.Get("EmpWin_BtnSave");
            if (txtListTitle != null) txtListTitle.Text = LocalizationService.Get("SchWin_ListTitle");

            if (dgSchedules != null && dgSchedules.Columns.Count >= 7)
            {
                dgSchedules.Columns[0].Header = LocalizationService.Get("Col_Id");
                dgSchedules.Columns[1].Header = LocalizationService.Get("SchCol_EmpId");
                dgSchedules.Columns[2].Header = LocalizationService.Get("SchCol_EmpName");
                dgSchedules.Columns[3].Header = LocalizationService.Get("SchCol_Shift");
                dgSchedules.Columns[4].Header = LocalizationService.Get("SchCol_Start");
                dgSchedules.Columns[5].Header = LocalizationService.Get("SchCol_End");
                dgSchedules.Columns[6].Header = LocalizationService.Get("SchCol_Desc");
            }
        }

        private void LoadData()
        {
            var employees = dbService.GetAllEmployees();
            cbEmployee.ItemsSource = employees;
            if (employees.Count > 0) cbEmployee.SelectedIndex = 0;

            var shifts = dbService.GetAllShifts();
            cbShift.ItemsSource = shifts;
            if (shifts.Count > 0) cbShift.SelectedIndex = 0;

            dpStartDate.SelectedDate = DateTime.Today;

            LoadSchedules();
        }

        private void LoadSchedules()
        {
            Schedules.Clear();
            foreach (var item in dbService.GetAllShiftSchedules())
            {
                Schedules.Add(item);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cbEmployee.SelectedValue == null)
            {
                MessageBox.Show(LocalizationService.Get("Msg_SelectEmployeeFirst"), LocalizationService.Get("MsgTitle_Warning"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbShift.SelectedValue == null)
            {
                MessageBox.Show(LocalizationService.Get("SchMsg_SelectShift"), LocalizationService.Get("MsgTitle_Warning"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!dpStartDate.SelectedDate.HasValue)
            {
                MessageBox.Show(LocalizationService.Get("SchMsg_SelectStart"), LocalizationService.Get("MsgTitle_Warning"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string uid = cbEmployee.SelectedValue.ToString();
            int sid = Convert.ToInt32(cbShift.SelectedValue);
            DateTime sDate = dpStartDate.SelectedDate.Value;
            DateTime? eDate = dpEndDate.SelectedDate;

            if (eDate.HasValue && eDate.Value < sDate)
            {
                MessageBox.Show(LocalizationService.Get("Msg_EndDateBeforeStartDate"), LocalizationService.Get("MsgTitle_Error"), MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var schedule = new EmployeeShiftSchedule
            {
                Id = selectedId,
                UserId = uid,
                ShiftId = sid,
                StartDate = sDate,
                EndDate = eDate,
                Description = txtDesc.Text?.Trim()
            };

            dbService.SaveShiftSchedule(schedule);
            LoadSchedules();
            BtnClear_Click(null, null);
            MessageBox.Show(LocalizationService.Get("Msg_ShiftScheduleSaved"), LocalizationService.Get("MsgTitle_Success"), MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show(LocalizationService.Get("Msg_SelectScheduleToDelete"), LocalizationService.Get("MsgTitle_Info"), MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var res = MessageBox.Show(LocalizationService.Get("Msg_ScheduleDeleteConfirm"), LocalizationService.Get("MsgTitle_DeleteConfirm"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res == MessageBoxResult.Yes)
            {
                dbService.DeleteShiftSchedule(selectedId);
                LoadSchedules();
                BtnClear_Click(null, null);
                MessageBox.Show(LocalizationService.Get("Msg_ScheduleDeleted"), LocalizationService.Get("MsgTitle_Info"), MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            selectedId = 0;
            dpStartDate.SelectedDate = DateTime.Today;
            dpEndDate.SelectedDate = null;
            txtDesc.Clear();
            dgSchedules.SelectedItem = null;
        }

        private void DgSchedules_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dgSchedules.SelectedItem is EmployeeShiftSchedule selected)
            {
                selectedId = selected.Id;
                cbEmployee.SelectedValue = selected.UserId;
                cbShift.SelectedValue = selected.ShiftId;
                dpStartDate.SelectedDate = selected.StartDate;
                dpEndDate.SelectedDate = selected.EndDate;
                txtDesc.Text = selected.Description;
            }
        }

        private void BtnHelp_Click(object sender, RoutedEventArgs e)
        {
            HelpInfoWindow.ShowHelp(this,
                LocalizationService.Get("SchHelpTitle_Main"),
                LocalizationService.Get("SchHelpDesc_Main"),
                LocalizationService.Get("HelpTip_ShiftSchedule"));
        }
    }
}
