const fs = require('fs');

const path = 'C:/Users/SaidNurs/Desktop/v5/zkteco/MainWindow.xaml.cs';
let content = fs.readFileSync(path, 'utf8');

const newExportDaily = `        private void BtnExportDailyAttendance_Click(object sender, RoutedEventArgs e)
        {
            if (ReportList == null || ReportList.Count == 0)
            {
                MessageBox.Show(LocalizationService.Get("Msg_NoDataToExport"), LocalizationService.Get("MsgTitle_Warning"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Kullanıcıya Format Seçeneği Sor (Sekme sekme mi düz mü?)
            var optWin = new ExcelExportOptionWindow { Owner = this };
            if (optWin.ShowDialog() != true || optWin.SelectedMode == ExcelExportMode.Cancel)
            {
                return;
            }
            ExcelExportMode exportMode = optWin.SelectedMode;

            int year = (int)(cbReportYear.SelectedItem ?? DateTime.Now.Year);
            int month = cbReportMonth.SelectedIndex;
            string monthSuffix = month == 0 ? "Tum_Yil" : month.ToString("D2");

            string lastDir = dbService?.GetSetting("LastExportDirectory", null);
            var sfd = new SaveFileDialog
            {
                InitialDirectory = (!string.IsNullOrEmpty(lastDir) && System.IO.Directory.Exists(lastDir)) ? lastDir : Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                FileName = $"PDKS_Tum_Personel_Gun_Gun_Puantaj_{year}_{monthSuffix}.xlsx"
            };

            if (sfd.ShowDialog() == true)
            {
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        if (exportMode == ExcelExportMode.MultiSheetPerPerson)
                        {
                            var grouped = ReportList.GroupBy(r => r.UserId).OrderBy(g => g.Key);
                            int sheetCount = 0;
                            foreach (var grp in grouped)
                            {
                                string empName = grp.FirstOrDefault()?.EmployeeName ?? grp.Key;
                                string safeSheetName = $"{grp.Key}_{empName}".Replace(":", "_").Replace("\\\\", "_").Replace("/", "_").Replace("?", "").Replace("*", "").Replace("[", "").Replace("]", "");
                                if (safeSheetName.Length > 28) safeSheetName = safeSheetName.Substring(0, 28);
                                if (workbook.Worksheets.Contains(safeSheetName)) safeSheetName += $"_{++sheetCount}";

                                var ws = workbook.Worksheets.Add(safeSheetName);
                                PopulateDailyExcelSheet(ws, grp);
                            }
                        }
                        else
                        {
                            var worksheet = workbook.Worksheets.Add("Günlük Puantaj");
                            PopulateDailyExcelSheet(worksheet, ReportList);
                        }

                        workbook.SaveAs(sfd.FileName);
                        try { dbService?.SetSetting("LastExportDirectory", System.IO.Path.GetDirectoryName(sfd.FileName)); } catch {}
                    }

                    MessageBox.Show(string.Format(LocalizationService.Get("Msg_ExcelExportSuccess"), sfd.FileName), LocalizationService.Get("MsgTitle_Success"), MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    Logger.LogException("BtnExportDailyAttendance_Click", ex);
                    MessageBox.Show("Excel oluşturma hatası: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }`;

const targetStart = 'private void BtnExportDailyAttendance_Click';
const targetEnd = 'private void CbReportGroup_SelectionChanged';

const idxStart = content.indexOf(targetStart);
const idxEnd = content.indexOf(targetEnd);

if (idxStart !== -1 && idxEnd !== -1) {
    content = content.slice(0, idxStart) + newExportDaily.trim() + '\n\n        ' + content.slice(idxEnd);
    fs.writeFileSync(path, content, 'utf8');
    console.log('Successfully replaced BtnExportDailyAttendance_Click!');
} else {
    console.error('Could not find start or end:', idxStart, idxEnd);
}
