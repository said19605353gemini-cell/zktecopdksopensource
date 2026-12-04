using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MaterialDesignThemes.Wpf;

namespace ZkPdksApp
{
    public partial class ShiftWindow : Window
    {
        private readonly DatabaseService dbService;
        public ObservableCollection<ShiftRule> Shifts { get; set; }
        private int selectedShiftId = 0;

        public ShiftWindow(DatabaseService db)
        {
            Shifts = new ObservableCollection<ShiftRule>();
            InitializeComponent();
            dbService = db;
            dgShifts.ItemsSource = Shifts;

            ApplyLocalization();
            cbRounding.SelectedIndex = 1;
            LoadGroups();
            LoadShifts();
        }

        private void ApplyLocalization()
        {
            Title = LocalizationService.Get("ShfWin_Title");
            txtPresetTitle.Text = LocalizationService.Get("ShfWin_PresetTitle");
            txtPresetSub.Text = LocalizationService.Get("ShfWin_PresetSub");
            btnPresetDay.Content = LocalizationService.Get("ShfWin_PresetDay");
            btnPresetNight.Content = LocalizationService.Get("ShfWin_PresetNight");
            btnPresetPartTime.Content = LocalizationService.Get("ShfWin_PresetPartTime");
            btnPresetEarly.Content = LocalizationService.Get("ShfWin_PresetEarly");

            txtDetailTitle.Text = LocalizationService.Get("ShfWin_DetailTitle");
            HintAssist.SetHint(txtShiftName, LocalizationService.Get("ShfWin_HintName"));

            lblShfIn.Text = LocalizationService.Get("ShfWin_LblIn");
            lblShfOut.Text = LocalizationService.Get("ShfWin_LblOut");
            lblReqWork.Text = LocalizationService.Get("ShfWin_LblReqWork");
            lblLunchMin.Text = LocalizationService.Get("ShfWin_LblLunch");
            chkOvernight.Content = LocalizationService.Get("ShfWin_ChkOvernight");

            lblGraceMin.Text = LocalizationService.Get("ShfWin_LblGrace");
            lblMinOtThresh.Text = LocalizationService.Get("ShfWin_LblMinOt");
            lblDailyMax.Text = LocalizationService.Get("ShfWin_LblDailyMax");
            lblWeeklyMax.Text = LocalizationService.Get("ShfWin_LblWeeklyMax");
            lblMonthlyMax.Text = LocalizationService.Get("ShfWin_LblMonthlyMax");
            lblDupSec.Text = LocalizationService.Get("ShfWin_LblDupSec");
            lblTargetGrp.Text = LocalizationService.Get("ShfWin_LblTargetGrp");

            gbShiftWindow.Header = LocalizationService.Get("ShfWin_WinGroupTitle");
            chkAllowEarlyInOt.Content = LocalizationService.Get("ShfWin_ChkEarlyOt");
            lblMorningMax.Text = LocalizationService.Get("ShfWin_LblMorningMax");
            lblOtStart.Text = LocalizationService.Get("ShfWin_LblOtStart");
            lblOtEnd.Text = LocalizationService.Get("ShfWin_LblOtEnd");
            chkExcludeOvernightOt.Content = LocalizationService.Get("ShfWin_ChkExcludeNight");
            chkDisableOtLimits.Content = LocalizationService.Get("ShfWin_ChkDisableLimits");

            chkApplyToAllMatching.Content = LocalizationService.Get("ShfWin_ChkApplyAll");
            lblWkdMult.Text = LocalizationService.Get("ShfWin_LblWkdMult");
            lblWknMult.Text = LocalizationService.Get("ShfWin_LblWknMult");
            lblHolMult.Text = LocalizationService.Get("ShfWin_LblHolMult");
            lblRounding.Text = LocalizationService.Get("ShfWin_LblRounding");

            cbiRound0.Content = LocalizationService.Get("ShfWin_Round0");
            cbiRound15.Content = LocalizationService.Get("ShfWin_Round15");
            cbiRound30.Content = LocalizationService.Get("ShfWin_Round30");
            cbiRound60.Content = LocalizationService.Get("ShfWin_Round60");

            lblRetroTitle.Text = LocalizationService.Get("ShfWin_RetroTitle");
            rbUpdateRetroactive.Content = LocalizationService.Get("ShfWin_RbRetro");
            rbKeepPastAsIs.Content = LocalizationService.Get("ShfWin_RbKeepPast");

            btnShiftClear.Content = LocalizationService.Get("EmpWin_BtnClear");
            btnShiftDelete.Content = LocalizationService.Get("EmpWin_BtnDelete");
            btnShiftSave.Content = LocalizationService.Get("EmpWin_BtnSave");

            txtShiftListTitle.Text = LocalizationService.Get("ShfWin_ListTitle");
            colShfId.Header = LocalizationService.Get("Col_Id");
            colShfName.Header = LocalizationService.Get("ShfCol_Name");
            colShfIn.Header = LocalizationService.Get("ShfCol_In");
            colShfOut.Header = LocalizationService.Get("ShfCol_Out");
            colShfReq.Header = LocalizationService.Get("ShfCol_Req");
            colShfGrp.Header = LocalizationService.Get("ShfCol_Grp");
            colShfMaxOt.Header = LocalizationService.Get("ShfCol_MaxOt");
            colShfWkd.Header = LocalizationService.Get("ShfCol_Wkd");
            colShfWkn.Header = LocalizationService.Get("ShfCol_Wkn");
            colShfEarlyChk.Header = LocalizationService.Get("ShfCol_EarlyChk");
            colShfMorningMax.Header = LocalizationService.Get("ShfCol_MorningMax");
            colShfOtEnd.Header = LocalizationService.Get("ShfCol_OtEnd");
            colShfNoLimit.Header = LocalizationService.Get("ShfCol_NoLimit");
            colShfThresh.Header = LocalizationService.Get("ShfCol_Thresh");
            colShfGrace.Header = LocalizationService.Get("ShfCol_Grace");
            colShfLunch.Header = LocalizationService.Get("ShfCol_Lunch");
            colShfNight.Header = LocalizationService.Get("ShfCol_Night");

            UpdateHelpButtonTooltips(this);
        }

        private void UpdateHelpButtonTooltips(DependencyObject node)
        {
            if (node == null) return;
            if (node is Button btn && btn.Tag is string tag)
            {
                string key = ResolveHelpKeyPrefix(tag) + "_T";
                string title = LocalizationService.Get(key);
                if (title != key && !string.IsNullOrWhiteSpace(title))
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
            var groups = dbService.GetAllGroupNames();
            var empTypes = dbService.GetAllEmploymentTypes();
            cbTargetGroup.Items.Clear();

            string allLabel = LocalizationService.Get("AllGroupTarget");
            cbTargetGroup.Items.Add(allLabel);

            foreach (var t in empTypes)
            {
                string disp = LocalizationService.TranslateEmploymentType(t);
                if (!cbTargetGroup.Items.Contains(disp))
                    cbTargetGroup.Items.Add(disp);
            }

            foreach (var g in groups)
            {
                string disp = LocalizationService.TranslateGroupName(g);
                if (!cbTargetGroup.Items.Contains(disp))
                    cbTargetGroup.Items.Add(disp);
            }
            cbTargetGroup.SelectedIndex = 0;
        }

        private void LoadShifts()
        {
            Shifts.Clear();
            var list = dbService.GetAllShifts();
            foreach (var item in list)
            {
                Shifts.Add(item);
            }
        }

        private static double ParseDoubleFlexible(string text, double fallback = 0)
        {
            if (string.IsNullOrWhiteSpace(text)) return fallback;
            string normalized = text.Trim().Replace(',', '.');
            if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double val))
                return val;
            return fallback;
        }

        private static string CanonicalTargetGroup(string rawTarget)
        {
            if (string.IsNullOrWhiteSpace(rawTarget)) return "Tümü";
            string trimmed = rawTarget.Trim();
            string canonicalGrp = LocalizationService.CanonicalGroupName(trimmed);
            if (!string.Equals(canonicalGrp, trimmed, StringComparison.OrdinalIgnoreCase) ||
                trimmed.Equals("Tümü", StringComparison.OrdinalIgnoreCase))
            {
                return canonicalGrp;
            }
            return LocalizationService.CanonicalEmploymentType(trimmed);
        }

        private static string DisplayTargetGroup(string rawTarget)
        {
            if (string.IsNullOrWhiteSpace(rawTarget) || rawTarget.Trim().Equals("Tümü", StringComparison.OrdinalIgnoreCase))
                return LocalizationService.Get("AllGroupTarget");

            string typeTranslated = LocalizationService.TranslateEmploymentType(rawTarget);
            if (!string.Equals(typeTranslated, rawTarget.Trim(), StringComparison.OrdinalIgnoreCase))
                return typeTranslated;

            return LocalizationService.TranslateGroupName(rawTarget);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string name = txtShiftName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(LocalizationService.Get("Msg_ShiftNameRequired"), LocalizationService.Get("MsgTitle_Warning"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!TimeSpan.TryParse(txtStartTime.Text.Trim(), out TimeSpan st) ||
                !TimeSpan.TryParse(txtEndTime.Text.Trim(), out TimeSpan et))
            {
                MessageBox.Show(LocalizationService.Get("Msg_ShiftTimeFormatInvalid"), LocalizationService.Get("MsgTitle_Warning"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int.TryParse(txtGraceMinutes.Text.Trim(), out int grace);
            int.TryParse(txtLunchMinutes.Text.Trim(), out int lunch);
            int.TryParse(txtDuplicateSeconds.Text.Trim(), out int dup);

            double maxOt = ParseDoubleFlexible(txtMaxDailyOt.Text, 3.0);
            double maxWeeklyOt = ParseDoubleFlexible(txtMaxWeeklyOt.Text, 15.0);
            double maxMonthlyOt = ParseDoubleFlexible(txtMaxMonthlyOt.Text, 45.0);
            double minOt = ParseDoubleFlexible(txtMinOtThreshold.Text, 30.0);
            double reqWork = ParseDoubleFlexible(txtReqWork.Text, 8.0);
            double earlyMaxOt = ParseDoubleFlexible(txtEarlyInMaxOt.Text, 1.0);
            double wkdMult = ParseDoubleFlexible(txtWeekdayMult.Text, 1.5);
            double wknMult = ParseDoubleFlexible(txtWeekendMult.Text, 2.0);
            double holMult = ParseDoubleFlexible(txtHolidayMult.Text, 2.0);

            string rawTarget = !string.IsNullOrWhiteSpace(cbTargetGroup.Text)
                ? cbTargetGroup.Text.Trim()
                : (cbTargetGroup.SelectedItem?.ToString() ?? "");
            string targetGrp = CanonicalTargetGroup(rawTarget);

            int rounding = 15;
            if (cbRounding.SelectedIndex == 0) rounding = 0;
            else if (cbRounding.SelectedIndex == 1) rounding = 15;
            else if (cbRounding.SelectedIndex == 2) rounding = 30;
            else if (cbRounding.SelectedIndex == 3) rounding = 60;

            TimeSpan.TryParse(txtOtWindowStart.Text.Trim(), out TimeSpan otStart);
            TimeSpan.TryParse(txtOtWindowEnd.Text.Trim(), out TimeSpan otEnd);
            if (otStart == TimeSpan.Zero) otStart = et;
            if (otEnd == TimeSpan.Zero) otEnd = et.Add(TimeSpan.FromHours(4));

            if (selectedShiftId > 0 && rbKeepPastAsIs.IsChecked == true)
            {
                var shift = new ShiftRule
                {
                    Id = 0,
                    Name = name + " (" + DateTime.Now.ToString("yyyy-MM-dd") + ")",
                    StartTime = st,
                    EndTime = et,
                    GracePeriodMinutes = grace,
                    LunchBreakMinutes = lunch,
                    DuplicateFilterSeconds = dup,
                    IsOvernight = chkOvernight.IsChecked == true,
                    MaxDailyOvertimeHours = maxOt > 0 ? maxOt : 3.0,
                    MaxWeeklyOvertimeHours = maxWeeklyOt > 0 ? maxWeeklyOt : 15.0,
                    MaxMonthlyOvertimeHours = maxMonthlyOt > 0 ? maxMonthlyOt : 45.0,
                    ExcludeOvernightOvertime = chkExcludeOvernightOt.IsChecked == true,
                    DisableOvertimeLimits = chkDisableOtLimits.IsChecked == true,
                    MinOvertimeThresholdMinutes = minOt >= 0 ? minOt : 30.0,
                    RequiredDailyWorkHours = reqWork > 0 ? reqWork : 8.0,
                    AllowEarlyInOvertime = chkAllowEarlyInOt.IsChecked == true,
                    EarlyInMaxOvertimeHours = earlyMaxOt > 0 ? earlyMaxOt : 1.0,
                    OvertimeWindowStart = otStart,
                    OvertimeWindowEnd = otEnd,
                    TargetGroup = targetGrp,
                    ApplyToAllMatchingEmployees = chkApplyToAllMatching.IsChecked == true,
                    WeekdayMultiplier = wkdMult > 0 ? wkdMult : 1.5,
                    WeekendMultiplier = wknMult > 0 ? wknMult : 2.0,
                    HolidayMultiplier = holMult > 0 ? holMult : 2.0,
                    RoundingMinutes = rounding
                };

                dbService.SaveShift(shift);
                LoadShifts();
                BtnClear_Click(null, null);
                MessageBox.Show(LocalizationService.Get("ShfMsg_CreatedNew"), LocalizationService.Get("MsgTitle_Success"), MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                var shift = new ShiftRule
                {
                    Id = selectedShiftId,
                    Name = name,
                    StartTime = st,
                    EndTime = et,
                    GracePeriodMinutes = grace,
                    LunchBreakMinutes = lunch,
                    DuplicateFilterSeconds = dup,
                    IsOvernight = chkOvernight.IsChecked == true,
                    MaxDailyOvertimeHours = maxOt > 0 ? maxOt : 3.0,
                    MaxWeeklyOvertimeHours = maxWeeklyOt > 0 ? maxWeeklyOt : 15.0,
                    MaxMonthlyOvertimeHours = maxMonthlyOt > 0 ? maxMonthlyOt : 45.0,
                    ExcludeOvernightOvertime = chkExcludeOvernightOt.IsChecked == true,
                    DisableOvertimeLimits = chkDisableOtLimits.IsChecked == true,
                    MinOvertimeThresholdMinutes = minOt >= 0 ? minOt : 30.0,
                    RequiredDailyWorkHours = reqWork > 0 ? reqWork : 8.0,
                    AllowEarlyInOvertime = chkAllowEarlyInOt.IsChecked == true,
                    EarlyInMaxOvertimeHours = earlyMaxOt > 0 ? earlyMaxOt : 1.0,
                    OvertimeWindowStart = otStart,
                    OvertimeWindowEnd = otEnd,
                    TargetGroup = targetGrp,
                    ApplyToAllMatchingEmployees = chkApplyToAllMatching.IsChecked == true,
                    WeekdayMultiplier = wkdMult > 0 ? wkdMult : 1.5,
                    WeekendMultiplier = wknMult > 0 ? wknMult : 2.0,
                    HolidayMultiplier = holMult > 0 ? holMult : 2.0,
                    RoundingMinutes = rounding
                };

                dbService.SaveShift(shift);
                LoadShifts();
                BtnClear_Click(null, null);
                MessageBox.Show(LocalizationService.Get("ShfMsg_UpdatedAll"), LocalizationService.Get("MsgTitle_Info"), MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DgShifts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgShifts.SelectedItem is ShiftRule selected)
            {
                selectedShiftId = selected.Id;
                txtShiftName.Text = selected.Name;
                txtStartTime.Text = selected.StartTime.ToString(@"hh\:mm\:ss");
                txtEndTime.Text = selected.EndTime.ToString(@"hh\:mm\:ss");
                txtGraceMinutes.Text = selected.GracePeriodMinutes.ToString(CultureInfo.InvariantCulture);
                txtLunchMinutes.Text = selected.LunchBreakMinutes.ToString(CultureInfo.InvariantCulture);
                txtDuplicateSeconds.Text = selected.DuplicateFilterSeconds.ToString(CultureInfo.InvariantCulture);
                chkOvernight.IsChecked = selected.IsOvernight;
                txtMaxDailyOt.Text = selected.MaxDailyOvertimeHours.ToString("0.0", CultureInfo.InvariantCulture);
                txtMaxWeeklyOt.Text = selected.MaxWeeklyOvertimeHours.ToString("0.0", CultureInfo.InvariantCulture);
                txtMaxMonthlyOt.Text = selected.MaxMonthlyOvertimeHours.ToString("0.0", CultureInfo.InvariantCulture);
                chkExcludeOvernightOt.IsChecked = selected.ExcludeOvernightOvertime;
                chkDisableOtLimits.IsChecked = selected.DisableOvertimeLimits;
                txtMinOtThreshold.Text = selected.MinOvertimeThresholdMinutes.ToString("0", CultureInfo.InvariantCulture);
                txtReqWork.Text = selected.RequiredDailyWorkHours.ToString("0.0", CultureInfo.InvariantCulture);
                chkAllowEarlyInOt.IsChecked = selected.AllowEarlyInOvertime;
                txtEarlyInMaxOt.Text = selected.EarlyInMaxOvertimeHours.ToString("0.0", CultureInfo.InvariantCulture);
                txtOtWindowStart.Text = selected.OvertimeWindowStart.ToString(@"hh\:mm\:ss");
                txtOtWindowEnd.Text = selected.OvertimeWindowEnd.ToString(@"hh\:mm\:ss");
                cbTargetGroup.Text = DisplayTargetGroup(selected.TargetGroup);
                chkApplyToAllMatching.IsChecked = selected.ApplyToAllMatchingEmployees;
                txtWeekdayMult.Text = selected.WeekdayMultiplier.ToString("0.0", CultureInfo.InvariantCulture);
                txtWeekendMult.Text = selected.WeekendMultiplier.ToString("0.0", CultureInfo.InvariantCulture);
                txtHolidayMult.Text = selected.HolidayMultiplier.ToString("0.0", CultureInfo.InvariantCulture);

                if (selected.RoundingMinutes == 0) cbRounding.SelectedIndex = 0;
                else if (selected.RoundingMinutes == 15) cbRounding.SelectedIndex = 1;
                else if (selected.RoundingMinutes == 30) cbRounding.SelectedIndex = 2;
                else if (selected.RoundingMinutes == 60) cbRounding.SelectedIndex = 3;
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            selectedShiftId = 0;
            txtShiftName.Clear();
            txtStartTime.Text = "08:30:00";
            txtEndTime.Text = "18:00:00";
            txtGraceMinutes.Text = "10";
            txtLunchMinutes.Text = "60";
            txtDuplicateSeconds.Text = "60";
            chkOvernight.IsChecked = false;
            txtMaxDailyOt.Text = "3.0";
            txtMaxWeeklyOt.Text = "15.0";
            txtMaxMonthlyOt.Text = "45.0";
            chkExcludeOvernightOt.IsChecked = false;
            chkDisableOtLimits.IsChecked = false;
            txtMinOtThreshold.Text = "30";
            txtReqWork.Text = "8.0";
            chkAllowEarlyInOt.IsChecked = false;
            txtEarlyInMaxOt.Text = "1.0";
            txtOtWindowStart.Text = "18:00:00";
            txtOtWindowEnd.Text = "22:00:00";
            if (cbTargetGroup.Items.Count > 0) cbTargetGroup.SelectedIndex = 0;
            chkApplyToAllMatching.IsChecked = true;
            txtWeekdayMult.Text = "1.5";
            txtWeekendMult.Text = "2.0";
            txtHolidayMult.Text = "2.0";
            cbRounding.SelectedIndex = 1;
            dgShifts.SelectedItem = null;
        }

        private void BtnDeleteShift_Click(object sender, RoutedEventArgs e)
        {
            if (selectedShiftId <= 0)
            {
                MessageBox.Show(LocalizationService.Get("ShfMsg_SelectToDelete"), LocalizationService.Get("MsgTitle_Info"), MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var res = MessageBox.Show(LocalizationService.Get("Msg_ShiftDeleteConfirm"), LocalizationService.Get("MsgTitle_DeleteConfirm"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res == MessageBoxResult.Yes)
            {
                dbService.DeleteShift(selectedShiftId);
                LoadShifts();
                BtnClear_Click(null, null);
                MessageBox.Show(LocalizationService.Get("Msg_ShiftDeletedSuccess"), LocalizationService.Get("MsgTitle_Info"), MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private static string PresetTitleWithoutEmoji(string key)
        {
            string raw = LocalizationService.Get(key) ?? "";
            int idx = raw.IndexOf(' ');
            if (idx > 0 && raw.Substring(0, idx).Any(c => !char.IsLetterOrDigit(c)))
            {
                return raw.Substring(idx + 1).Trim();
            }
            return raw;
        }

        private void BtnPresetDayStandard_Click(object sender, RoutedEventArgs e)
        {
            txtShiftName.Text = PresetTitleWithoutEmoji("ShfWin_PresetDay");
            txtStartTime.Text = "08:30:00";
            txtEndTime.Text = "18:00:00";
            txtReqWork.Text = "8.5";
            txtLunchMinutes.Text = "60";
            txtGraceMinutes.Text = "10";
            chkOvernight.IsChecked = false;
            txtOtWindowStart.Text = "18:00:00";
            txtOtWindowEnd.Text = "22:00:00";
            chkAllowEarlyInOt.IsChecked = false;
            txtEarlyInMaxOt.Text = "1.0";
            txtMaxDailyOt.Text = "3.0";
        }

        private void BtnPresetNight_Click(object sender, RoutedEventArgs e)
        {
            txtShiftName.Text = PresetTitleWithoutEmoji("ShfWin_PresetNight");
            txtStartTime.Text = "22:00:00";
            txtEndTime.Text = "06:00:00";
            txtReqWork.Text = "7.5";
            txtLunchMinutes.Text = "45";
            txtGraceMinutes.Text = "10";
            chkOvernight.IsChecked = true;
            txtOtWindowStart.Text = "06:00:00";
            txtOtWindowEnd.Text = "09:00:00";
            chkAllowEarlyInOt.IsChecked = true;
            txtEarlyInMaxOt.Text = "1.0";
            txtMaxDailyOt.Text = "3.0";
        }

        private void BtnPresetPartTime_Click(object sender, RoutedEventArgs e)
        {
            txtShiftName.Text = PresetTitleWithoutEmoji("ShfWin_PresetPartTime");
            txtStartTime.Text = "13:00:00";
            txtEndTime.Text = "18:00:00";
            txtReqWork.Text = "5.0";
            txtLunchMinutes.Text = "15";
            txtGraceMinutes.Text = "10";
            chkOvernight.IsChecked = false;
            txtOtWindowStart.Text = "18:00:00";
            txtOtWindowEnd.Text = "20:00:00";
            chkAllowEarlyInOt.IsChecked = false;
            txtEarlyInMaxOt.Text = "0.5";
            txtMaxDailyOt.Text = "2.0";
        }

        private void BtnPresetEarly_Click(object sender, RoutedEventArgs e)
        {
            txtShiftName.Text = PresetTitleWithoutEmoji("ShfWin_PresetEarly");
            txtStartTime.Text = "07:00:00";
            txtEndTime.Text = "15:30:00";
            txtReqWork.Text = "8.0";
            txtLunchMinutes.Text = "45";
            txtGraceMinutes.Text = "10";
            chkOvernight.IsChecked = false;
            txtOtWindowStart.Text = "15:30:00";
            txtOtWindowEnd.Text = "19:30:00";
            chkAllowEarlyInOt.IsChecked = true;
            txtEarlyInMaxOt.Text = "1.0";
            txtMaxDailyOt.Text = "3.0";
        }

        private static string ResolveHelpKeyPrefix(string tag)
        {
            switch (tag)
            {
                case "DuplicateSeconds": return "ShfHelp_DupSec";
                case "TargetGroup": return "ShfHelp_TargetGrp";
                case "ExcludeOvernight": return "ShfHelp_ExcludeNight";
                case "DisableOtLimits": return "ShfHelp_DisableLimits";
                case "ApplyToAllMatching": return "ShfHelp_ApplyAll";
                case "RetroactiveChoice": return "ShfHelp_Retro";
                case "ShiftClear": return "ShfHelp_Clear";
                case "ShiftDelete": return "ShfHelp_Delete";
                case "ShiftSave": return "ShfHelp_Save";
                default: return $"ShfHelp_{tag}";
            }
        }

        private void BtnHelp_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement elem && elem.Tag is string tag)
            {
                ShowShiftHelp(tag);
            }
        }

        private void ShowShiftHelp(string tag)
        {
            string prefix = ResolveHelpKeyPrefix(tag);
            string titleKey = prefix + "_T";
            string descKey = prefix + "_D";
            string title = LocalizationService.Get(titleKey);
            string desc = LocalizationService.Get(descKey);
            if (title == titleKey) title = LocalizationService.Get("HelpDialog_Title");
            if (desc == descKey) desc = "";

            HelpInfoWindow.ShowHelp(this, title, desc, "");
        }
    }
}
