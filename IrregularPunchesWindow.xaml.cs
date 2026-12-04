using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ClosedXML.Excel;
using Microsoft.Win32;

namespace ZkPdksApp
{
    public partial class IrregularPunchesWindow : Window
    {
        private List<ShiftAttendanceResult> rawIrregularList = new List<ShiftAttendanceResult>();
        public ObservableCollection<ShiftAttendanceResult> IrregularList { get; set; }
        private bool isLoaded = false;

        public IrregularPunchesWindow(IEnumerable<ShiftAttendanceResult> allResults)
        {
            IrregularList = new ObservableCollection<ShiftAttendanceResult>();
            InitializeComponent();
            dgIrregular.ItemsSource = IrregularList;

            ApplyLocalization();
            isLoaded = true;
            if (cbIrregularTypeFilter != null) cbIrregularTypeFilter.SelectedIndex = 0;

            LoadData(allResults);
        }

        private void ApplyLocalization()
        {
            Title = LocalizationService.Get("IrrWin_Title");
            if (txtHeaderTitle != null) txtHeaderTitle.Text = LocalizationService.Get("IrrWin_Header");
            if (txtHeaderSub != null) txtHeaderSub.Text = LocalizationService.Get("IrrWin_Sub");
            if (btnExportExcel != null) btnExportExcel.Content = LocalizationService.Get("IrrWin_BtnExport");
            if (lblKpiTotal != null) lblKpiTotal.Text = LocalizationService.Get("IrrWin_KpiTotal");
            if (lblKpiMissing != null) lblKpiMissing.Text = LocalizationService.Get("IrrWin_KpiMissing");
            if (lblKpiLateEarly != null) lblKpiLateEarly.Text = LocalizationService.Get("IrrWin_KpiLateEarly");

            if (txtSearchName != null) MaterialDesignThemes.Wpf.HintAssist.SetHint(txtSearchName, LocalizationService.Get("IrrWin_HintSearchName"));
            if (txtSearchTc != null) MaterialDesignThemes.Wpf.HintAssist.SetHint(txtSearchTc, LocalizationService.Get("IrrWin_HintSearchTc"));
            if (lblFilterType != null) lblFilterType.Text = LocalizationService.Get("IrrWin_LblType");
            if (btnClearDate != null) btnClearDate.ToolTip = LocalizationService.Get("Tip_ClearDate");
            if (txtBtnClearFilters != null) txtBtnClearFilters.Text = LocalizationService.Get("IrrWin_BtnClear");

            if (cbIrregularTypeFilter != null && cbIrregularTypeFilter.Items.Count >= 5)
            {
                ((ComboBoxItem)cbIrregularTypeFilter.Items[0]).Content = LocalizationService.Get("IrrWin_TypeAll");
                ((ComboBoxItem)cbIrregularTypeFilter.Items[1]).Content = LocalizationService.Get("IrrWin_TypeMissing");
                ((ComboBoxItem)cbIrregularTypeFilter.Items[2]).Content = LocalizationService.Get("IrrWin_TypeLate");
                ((ComboBoxItem)cbIrregularTypeFilter.Items[3]).Content = LocalizationService.Get("IrrWin_TypeEarly");
                ((ComboBoxItem)cbIrregularTypeFilter.Items[4]).Content = LocalizationService.Get("IrrWin_TypeIncomplete");
            }

            if (dgIrregular != null && dgIrregular.Columns.Count >= 12)
            {
                dgIrregular.Columns[0].Header = LocalizationService.Get("Col_Id");
                dgIrregular.Columns[1].Header = LocalizationService.Get("Col_Name");
                dgIrregular.Columns[2].Header = LocalizationService.Get("Col_Tc");
                dgIrregular.Columns[3].Header = LocalizationService.Get("Col_Group");
                dgIrregular.Columns[4].Header = LocalizationService.Get("Col_Type");
                dgIrregular.Columns[5].Header = LocalizationService.Get("Col_Date");
                dgIrregular.Columns[6].Header = LocalizationService.Get("Col_Day");
                dgIrregular.Columns[7].Header = LocalizationService.Get("Col_FirstIn");
                dgIrregular.Columns[8].Header = LocalizationService.Get("Col_LastOut");
                dgIrregular.Columns[9].Header = LocalizationService.Get("Col_LateMin");
                dgIrregular.Columns[10].Header = LocalizationService.Get("Col_Missing");
                dgIrregular.Columns[11].Header = LocalizationService.Get("IrrCol_Reason");
            }
        }

        private bool IsMissingOutRecord(ShiftAttendanceResult r)
        {
            return r.IsSinglePunch || r.ActualLastOut == "-" ||
                   (!string.IsNullOrEmpty(r.Status) && (r.Status.Contains("Çıkış Yok") || r.Status.Contains("Tek Basım")));
        }

        private void LoadData(IEnumerable<ShiftAttendanceResult> allResults)
        {
            if (allResults == null) return;

            rawIrregularList = allResults
                .Where(r => r.IsIrregular)
                .OrderByDescending(r => r.DateString)
                .ThenBy(r => r.EmployeeName)
                .ToList();

            int missingOutCount = rawIrregularList.Count(IsMissingOutRecord);
            int lateEarlyCount = rawIrregularList.Count(r => r.LateMinutes > 0 || r.EarlyLeaveMinutes > 0);

            if (txtTotalIrregular != null) txtTotalIrregular.Text = string.Format(LocalizationService.Get("IrrWin_CountFmt"), rawIrregularList.Count);
            if (txtMissingOut != null) txtMissingOut.Text = string.Format(LocalizationService.Get("IrrWin_KpiPersonFmt"), missingOutCount);
            if (txtLateEarly != null) txtLateEarly.Text = string.Format(LocalizationService.Get("IrrWin_CountFmt"), lateEarlyCount);

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (!isLoaded || IrregularList == null || rawIrregularList == null) return;

            string searchName = txtSearchName?.Text?.Trim();
            string searchTc = txtSearchTc?.Text?.Trim();
            DateTime? searchDate = dpSearchDate?.SelectedDate;
            int typeIdx = cbIrregularTypeFilter != null ? cbIrregularTypeFilter.SelectedIndex : 0;

            var query = rawIrregularList.AsEnumerable();

            if (!string.IsNullOrEmpty(searchName))
            {
                query = query.Where(r =>
                    (!string.IsNullOrEmpty(r.EmployeeName) && r.EmployeeName.IndexOf(searchName, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(r.LocalizedEmployeeName) && r.LocalizedEmployeeName.IndexOf(searchName, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(r.UserId) && r.UserId.IndexOf(searchName, StringComparison.OrdinalIgnoreCase) >= 0));
            }

            if (!string.IsNullOrEmpty(searchTc))
            {
                query = query.Where(r => !string.IsNullOrEmpty(r.TcNo) && r.TcNo.IndexOf(searchTc, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (searchDate.HasValue)
            {
                string dtStr = searchDate.Value.ToString("yyyy-MM-dd");
                query = query.Where(r => !string.IsNullOrEmpty(r.DateString) && r.DateString.StartsWith(dtStr));
            }

            if (typeIdx == 1) query = query.Where(IsMissingOutRecord);
            else if (typeIdx == 2) query = query.Where(r => r.LateMinutes > 0);
            else if (typeIdx == 3) query = query.Where(r => r.EarlyLeaveMinutes > 0);
            else if (typeIdx == 4) query = query.Where(r => r.MissingWorkHours > 0);

            IrregularList.Clear();
            int count = 0;
            foreach (var item in query)
            {
                IrregularList.Add(item);
                count++;
            }

            if (txtFilteredCount != null)
            {
                txtFilteredCount.Text = string.Format(LocalizationService.Get("IrrWin_CountFmt"), count);
            }
        }

        private void TxtFilter_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void DpSearchDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void CbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void BtnClearDate_Click(object sender, RoutedEventArgs e)
        {
            if (dpSearchDate != null) dpSearchDate.SelectedDate = null;
            ApplyFilters();
        }

        private void BtnClearAllFilters_Click(object sender, RoutedEventArgs e)
        {
            if (txtSearchName != null) txtSearchName.Text = "";
            if (txtSearchTc != null) txtSearchTc.Text = "";
            if (dpSearchDate != null) dpSearchDate.SelectedDate = null;
            if (cbIrregularTypeFilter != null) cbIrregularTypeFilter.SelectedIndex = 0;
            ApplyFilters();
        }

        private void BtnHelp_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement elem && elem.Tag is string tag)
            {
                string title = LocalizationService.Get("HelpTitle_General");
                string desc = LocalizationService.Get("HelpDesc_General");
                string tip = "";

                switch (tag)
                {
                    case "ExportExcel":
                        title = LocalizationService.Get("IrrHelp_Export_T");
                        desc = LocalizationService.Get("IrrHelp_Export_D");
                        break;
                    case "KpiTotalIrregular":
                        title = LocalizationService.Get("IrrHelp_KpiTotal_T");
                        desc = LocalizationService.Get("IrrHelp_KpiTotal_D");
                        break;
                    case "KpiMissingOut":
                        title = LocalizationService.Get("IrrHelp_KpiMissing_T");
                        desc = LocalizationService.Get("IrrHelp_KpiMissing_D");
                        break;
                    case "KpiLateEarly":
                        title = LocalizationService.Get("IrrHelp_KpiLateEarly_T");
                        desc = LocalizationService.Get("IrrHelp_KpiLateEarly_D");
                        break;
                    case "SearchName":
                        title = LocalizationService.Get("EmpHelp_ListSearchName_T");
                        desc = LocalizationService.Get("EmpHelp_ListSearchName_D");
                        break;
                    case "SearchTc":
                        title = LocalizationService.Get("EmpHelp_ListSearchTc_T");
                        desc = LocalizationService.Get("EmpHelp_ListSearchTc_D");
                        break;
                    case "SearchDate":
                        title = LocalizationService.Get("HelpTitle_LogDateFilter");
                        desc = LocalizationService.Get("HelpDesc_LogDateFilter");
                        break;
                    case "IrregularType":
                        title = LocalizationService.Get("IrrWin_Title");
                        desc = LocalizationService.Get("IrrWin_Sub");
                        break;
                    case "ClearFilters":
                        title = LocalizationService.Get("HelpTitle_ClearFilters");
                        desc = LocalizationService.Get("HelpDesc_ClearFilters");
                        break;
                }

                HelpInfoWindow.ShowHelp(this, title, desc, tip);
            }
        }

        private void BtnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            if (IrregularList.Count == 0)
            {
                MessageBox.Show(LocalizationService.Get("Irr_NoData"), LocalizationService.Get("MsgTitle_Info"), MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var sfd = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"PDKS_Irregular_Punches_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            if (sfd.ShowDialog() == true)
            {
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add(LocalizationService.Get("BtnIrregularPunches"));
                        worksheet.Cell(1, 1).Value = LocalizationService.Get("IrrWin_Header");
                        var titleRange = worksheet.Range(1, 1, 1, 11);
                        titleRange.Merge();
                        titleRange.Style.Font.Bold = true;
                        titleRange.Style.Font.FontSize = 14;
                        titleRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#991B1B");
                        titleRange.Style.Font.FontColor = XLColor.White;

                        string[] headers = {
                            LocalizationService.Get("Col_Id"),
                            LocalizationService.Get("Col_Name"),
                            LocalizationService.Get("Col_Tc"),
                            LocalizationService.Get("Col_Group"),
                            LocalizationService.Get("Col_Type"),
                            LocalizationService.Get("Col_Date"),
                            LocalizationService.Get("Col_Day"),
                            LocalizationService.Get("Col_FirstIn"),
                            LocalizationService.Get("Col_LastOut"),
                            LocalizationService.Get("Col_LateMin"),
                            LocalizationService.Get("IrrCol_Reason")
                        };

                        for (int col = 0; col < headers.Length; col++)
                        {
                            worksheet.Cell(3, col + 1).Value = headers[col];
                            worksheet.Cell(3, col + 1).Style.Font.Bold = true;
                            worksheet.Cell(3, col + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#FEE2E2");
                            worksheet.Cell(3, col + 1).Style.Font.FontColor = XLColor.FromHtml("#991B1B");
                        }

                        int row = 4;
                        foreach (var item in IrregularList)
                        {
                            worksheet.Cell(row, 1).Value = item.UserId ?? "";
                            worksheet.Cell(row, 2).Value = item.LocalizedEmployeeName ?? "";
                            worksheet.Cell(row, 3).Value = item.TcNo ?? "";
                            worksheet.Cell(row, 4).Value = item.LocalizedGroupName ?? "";
                            worksheet.Cell(row, 5).Value = item.LocalizedEmploymentType ?? "";
                            worksheet.Cell(row, 6).Value = item.DateString ?? "";
                            worksheet.Cell(row, 7).Value = item.LocalizedDayType ?? "";
                            worksheet.Cell(row, 8).Value = item.ActualFirstIn ?? "";
                            worksheet.Cell(row, 9).Value = item.ActualLastOut ?? "";
                            worksheet.Cell(row, 10).Value = item.LateMinutes;
                            worksheet.Cell(row, 11).Value = item.LocalizedStatus ?? "";

                            worksheet.Cell(row, 11).Style.Font.Bold = true;
                            worksheet.Cell(row, 11).Style.Font.FontColor = XLColor.FromHtml("#DC2626");
                            row++;
                        }

                        worksheet.Columns().AdjustToContents();
                        workbook.SaveAs(sfd.FileName);
                    }

                    MessageBox.Show(string.Format(LocalizationService.Get("Msg_ExcelExportSuccess"), sfd.FileName), LocalizationService.Get("MsgTitle_Success"), MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (System.IO.IOException)
                {
                    MessageBox.Show(LocalizationService.Get("Msg_ExcelFileLocked"), LocalizationService.Get("MsgTitle_Warning"), MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(string.Format(LocalizationService.Get("Msg_ExcelExportError"), ex.Message), LocalizationService.Get("MsgTitle_Error"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
