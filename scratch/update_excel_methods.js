const fs = require('fs');

const path = 'C:/Users/SaidNurs/Desktop/v5/zkteco/MainWindow.xaml.cs';
let content = fs.readFileSync(path, 'utf8');

const helperMethods = `
        private void PopulateMonthlyExcelSheet(IXLWorksheet worksheet, IEnumerable<ShiftAttendanceResult> items)
        {
            worksheet.Cell(1, 1).Value = "Personel ID";
            worksheet.Cell(1, 2).Value = "Ad Soyad";
            worksheet.Cell(1, 3).Value = "T.C. Kimlik No";
            worksheet.Cell(1, 4).Value = "Durum / Statü";
            worksheet.Cell(1, 5).Value = "Grup";
            worksheet.Cell(1, 6).Value = "İstihdam Türü";
            worksheet.Cell(1, 7).Value = "İşe Giriş (Aktif Tarihi)";
            worksheet.Cell(1, 8).Value = "Ayrılış (Pasif Tarihi)";
            worksheet.Cell(1, 9).Value = "Departman";
            worksheet.Cell(1, 10).Value = "Birim";
            worksheet.Cell(1, 11).Value = "Unvan";
            worksheet.Cell(1, 12).Value = "Şirket / Şube";
            worksheet.Cell(1, 13).Value = "Kart (RFID) No";
            worksheet.Cell(1, 14).Value = "Şahsi Telefon";
            worksheet.Cell(1, 15).Value = "Firma Telefonu";
            worksheet.Cell(1, 16).Value = "Vardiya";
            worksheet.Cell(1, 17).Value = "Tarih";
            worksheet.Cell(1, 18).Value = "Gün";
            worksheet.Cell(1, 19).Value = "İlk Giriş";
            worksheet.Cell(1, 20).Value = "Son Çıkış";
            worksheet.Cell(1, 21).Value = "12 Öncesi Çal.(Saat)";
            worksheet.Cell(1, 22).Value = "12 Sonrası Gece Çal.(Saat)";
            worksheet.Cell(1, 23).Value = "Fiili Mola (dk)";
            worksheet.Cell(1, 24).Value = "Mola Aşımı (dk)";
            worksheet.Cell(1, 25).Value = "Net Toplam (Saat)";
            worksheet.Cell(1, 26).Value = "Sabah Mesaisi (Saat)";
            worksheet.Cell(1, 27).Value = "Akşam Mesaisi (Saat)";
            worksheet.Cell(1, 28).Value = "Gece Mesaisi (Saat)";
            worksheet.Cell(1, 29).Value = "Ham Mesai (Saat)";
            worksheet.Cell(1, 30).Value = "Çarpan";
            worksheet.Cell(1, 31).Value = "Hakediş Mesai (Saat)";
            worksheet.Cell(1, 32).Value = "İptal/Aşan Mesai (Saat)";
            worksheet.Cell(1, 33).Value = "Geç Kalma (dk)";
            worksheet.Cell(1, 34).Value = "Eksik Çalışma (Saat)";
            worksheet.Cell(1, 35).Value = "Mesai / Devamsızlık Durumu";

            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#1B5E20");
            headerRow.Style.Font.FontColor = XLColor.White;

            int row = 2;
            foreach (var item in items)
            {
                worksheet.Cell(row, 1).Value = item.UserId ?? "";
                worksheet.Cell(row, 2).Value = item.EmployeeName ?? "";
                worksheet.Cell(row, 3).Value = item.TcNo ?? "";
                worksheet.Cell(row, 4).Value = item.EmployeeStatus ?? "Aktif";
                worksheet.Cell(row, 5).Value = item.GroupName ?? "Genel";
                worksheet.Cell(row, 6).Value = item.EmploymentType ?? "Kadrolu";
                worksheet.Cell(row, 7).Value = item.HireDate ?? "";
                worksheet.Cell(row, 8).Value = item.LeaveDate ?? "";
                worksheet.Cell(row, 9).Value = item.Department ?? "";
                worksheet.Cell(row, 10).Value = item.Unit ?? "";
                worksheet.Cell(row, 11).Value = item.Title ?? "";
                worksheet.Cell(row, 12).Value = !string.IsNullOrEmpty(item.Company) ? \`\${item.Company} / \${item.Branch ?? ""}\` : "";
                worksheet.Cell(row, 13).Value = item.CardNo ?? "";
                worksheet.Cell(row, 14).Value = item.Phone ?? "";
                worksheet.Cell(row, 15).Value = item.CompanyPhone ?? "";
                worksheet.Cell(row, 16).Value = item.ShiftName ?? "";
                worksheet.Cell(row, 17).Value = item.DateString ?? "";
                worksheet.Cell(row, 18).Value = item.DayType ?? "";
                worksheet.Cell(row, 19).Value = item.ActualFirstIn ?? "";
                worksheet.Cell(row, 20).Value = item.ActualLastOut ?? "";
                worksheet.Cell(row, 21).Value = item.DayWorkHours;
                worksheet.Cell(row, 22).Value = item.NightWorkHours;
                worksheet.Cell(row, 23).Value = item.ActualBreakMinutes;
                worksheet.Cell(row, 24).Value = item.ExcessBreakMinutes;
                worksheet.Cell(row, 25).Value = item.NetWorkHours;
                worksheet.Cell(row, 26).Value = item.MorningOvertimeHours;
                worksheet.Cell(row, 27).Value = item.EveningOvertimeHours;
                worksheet.Cell(row, 28).Value = item.NightShiftOvertimeHours;
                worksheet.Cell(row, 29).Value = item.CalculatedOvertime;
                worksheet.Cell(row, 30).Value = item.OvertimeMultiplier;
                worksheet.Cell(row, 31).Value = item.WeightedOvertimeHours;
                worksheet.Cell(row, 32).Value = item.RejectedOvertime;
                worksheet.Cell(row, 33).Value = item.LateMinutes;
                worksheet.Cell(row, 34).Value = item.MissingWorkHours;
                worksheet.Cell(row, 35).Value = item.Status ?? "";

                if (item.NightWorkHours > 0)
                {
                    worksheet.Cell(row, 22).Style.Font.FontColor = XLColor.FromHtml("#0D47A1");
                    worksheet.Cell(row, 22).Style.Font.Bold = true;
                    worksheet.Cell(row, 28).Style.Font.FontColor = XLColor.FromHtml("#0D47A1");
                    worksheet.Cell(row, 28).Style.Font.Bold = true;
                }

                if (item.MorningOvertimeHours > 0)
                {
                    worksheet.Cell(row, 26).Style.Font.FontColor = XLColor.FromHtml("#D97706");
                    worksheet.Cell(row, 26).Style.Font.Bold = true;
                }

                if (item.ApprovedOvertime > 0)
                {
                    worksheet.Cell(row, 29).Style.Font.FontColor = XLColor.FromHtml("#1B5E20");
                    worksheet.Cell(row, 31).Style.Font.FontColor = XLColor.FromHtml("#1B5E20");
                    worksheet.Cell(row, 31).Style.Font.Bold = true;
                }

                if (item.ExcessBreakMinutes > 0)
                {
                    worksheet.Cell(row, 24).Style.Font.FontColor = XLColor.FromHtml("#DC2626");
                    worksheet.Cell(row, 24).Style.Font.Bold = true;
                }

                if (item.RejectedOvertime > 0)
                {
                    worksheet.Cell(row, 32).Style.Font.FontColor = XLColor.FromHtml("#C62828");
                    worksheet.Cell(row, 32).Style.Font.Bold = true;
                }

                if (item.LateMinutes > 0 || item.MissingWorkHours > 0)
                {
                    worksheet.Cell(row, 33).Style.Font.FontColor = XLColor.FromHtml("#E65100");
                    worksheet.Cell(row, 34).Style.Font.FontColor = XLColor.FromHtml("#C62828");
                    worksheet.Cell(row, 34).Style.Font.Bold = true;
                }

                row++;
            }

            worksheet.Columns().AdjustToContents();
        }

        private void PopulateDailyExcelSheet(IXLWorksheet worksheet, IEnumerable<ShiftAttendanceResult> items)
        {
            worksheet.Cell(1, 1).Value = "Tarih";
            worksheet.Cell(1, 2).Value = "Gün";
            worksheet.Cell(1, 3).Value = "Personel ID";
            worksheet.Cell(1, 4).Value = "Ad Soyad";
            worksheet.Cell(1, 5).Value = "T.C. Kimlik No";
            worksheet.Cell(1, 6).Value = "Durum / Statü";
            worksheet.Cell(1, 7).Value = "Grup";
            worksheet.Cell(1, 8).Value = "İstihdam Türü";
            worksheet.Cell(1, 9).Value = "İşe Giriş (Aktif Tarihi)";
            worksheet.Cell(1, 10).Value = "Ayrılış (Pasif Tarihi)";
            worksheet.Cell(1, 11).Value = "Departman";
            worksheet.Cell(1, 12).Value = "Birim";
            worksheet.Cell(1, 13).Value = "Unvan";
            worksheet.Cell(1, 14).Value = "Şirket / Şube";
            worksheet.Cell(1, 15).Value = "Kart (RFID) No";
            worksheet.Cell(1, 16).Value = "Şahsi Telefon";
            worksheet.Cell(1, 17).Value = "Firma Telefonu";
            worksheet.Cell(1, 18).Value = "Vardiya";
            worksheet.Cell(1, 19).Value = "İlk Giriş";
            worksheet.Cell(1, 20).Value = "Son Çıkış";
            worksheet.Cell(1, 21).Value = "12 Öncesi Çal.(s)";
            worksheet.Cell(1, 22).Value = "12 Sonrası Gece Çal.(s)";
            worksheet.Cell(1, 23).Value = "Fiili Mola (dk)";
            worksheet.Cell(1, 24).Value = "Mola Aşımı (dk)";
            worksheet.Cell(1, 25).Value = "Net Çalışma (s)";
            worksheet.Cell(1, 26).Value = "Sabah Mesaisi (s)";
            worksheet.Cell(1, 27).Value = "Akşam Mesaisi (s)";
            worksheet.Cell(1, 28).Value = "Gece Mesaisi (s)";
            worksheet.Cell(1, 29).Value = "Hakediş Mesai (s)";
            worksheet.Cell(1, 30).Value = "Geç Kalma (dk)";
            worksheet.Cell(1, 31).Value = "Eksik (s)";
            worksheet.Cell(1, 32).Value = "Puantaj Durumu";

            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#0F766E");
            headerRow.Style.Font.FontColor = XLColor.White;

            int row = 2;
            foreach (var item in items.OrderBy(x => x.DateString).ThenBy(x => x.EmployeeName))
            {
                worksheet.Cell(row, 1).Value = item.DateString ?? "";
                worksheet.Cell(row, 2).Value = item.DayType ?? "";
                worksheet.Cell(row, 3).Value = item.UserId ?? "";
                worksheet.Cell(row, 4).Value = item.EmployeeName ?? "";
                worksheet.Cell(row, 5).Value = item.TcNo ?? "";
                worksheet.Cell(row, 6).Value = item.EmployeeStatus ?? "Aktif";
                worksheet.Cell(row, 7).Value = item.GroupName ?? "Genel";
                worksheet.Cell(row, 8).Value = item.EmploymentType ?? "Kadrolu";
                worksheet.Cell(row, 9).Value = item.HireDate ?? "";
                worksheet.Cell(row, 10).Value = item.LeaveDate ?? "";
                worksheet.Cell(row, 11).Value = item.Department ?? "";
                worksheet.Cell(row, 12).Value = item.Unit ?? "";
                worksheet.Cell(row, 13).Value = item.Title ?? "";
                worksheet.Cell(row, 14).Value = !string.IsNullOrEmpty(item.Company) ? \`\${item.Company} / \${item.Branch ?? ""}\` : "";
                worksheet.Cell(row, 15).Value = item.CardNo ?? "";
                worksheet.Cell(row, 16).Value = item.Phone ?? "";
                worksheet.Cell(row, 17).Value = item.CompanyPhone ?? "";
                worksheet.Cell(row, 18).Value = item.ShiftName ?? "";
                worksheet.Cell(row, 19).Value = item.ActualFirstIn ?? "";
                worksheet.Cell(row, 20).Value = item.ActualLastOut ?? "";
                worksheet.Cell(row, 21).Value = item.DayWorkHours;
                worksheet.Cell(row, 22).Value = item.NightWorkHours;
                worksheet.Cell(row, 23).Value = item.ActualBreakMinutes;
                worksheet.Cell(row, 24).Value = item.ExcessBreakMinutes;
                worksheet.Cell(row, 25).Value = item.NetWorkHours;
                worksheet.Cell(row, 26).Value = item.MorningOvertimeHours;
                worksheet.Cell(row, 27).Value = item.EveningOvertimeHours;
                worksheet.Cell(row, 28).Value = item.NightShiftOvertimeHours;
                worksheet.Cell(row, 29).Value = item.WeightedOvertimeHours;
                worksheet.Cell(row, 30).Value = item.LateMinutes;
                worksheet.Cell(row, 31).Value = item.MissingWorkHours;
                worksheet.Cell(row, 32).Value = item.Status ?? "";

                if (item.NightWorkHours > 0)
                {
                    worksheet.Cell(row, 22).Style.Font.FontColor = XLColor.FromHtml("#0D47A1");
                    worksheet.Cell(row, 22).Style.Font.Bold = true;
                }

                if (item.WeightedOvertimeHours > 0)
                {
                    worksheet.Cell(row, 29).Style.Font.FontColor = XLColor.FromHtml("#047857");
                    worksheet.Cell(row, 29).Style.Font.Bold = true;
                }

                if (item.LateMinutes > 0 || item.MissingWorkHours > 0)
                {
                    worksheet.Cell(row, 30).Style.Font.FontColor = XLColor.FromHtml("#E65100");
                    worksheet.Cell(row, 31).Style.Font.FontColor = XLColor.FromHtml("#C62828");
                    worksheet.Cell(row, 31).Style.Font.Bold = true;
                }

                row++;
            }

            worksheet.Columns().AdjustToContents();
        }
`;

// Replace BtnExportMonthlyReport_Click
const newExportMonthly = `        private void BtnExportMonthlyReport_Click(object sender, RoutedEventArgs e)
        {
            try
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

                int year = (cbReportYear != null && cbReportYear.SelectedItem != null) 
                    ? (int)cbReportYear.SelectedItem 
                    : DateTime.Now.Year;
                int month = (cbReportMonth != null && cbReportMonth.SelectedIndex >= 0) 
                    ? cbReportMonth.SelectedIndex 
                    : DateTime.Now.Month;
                string monthSuffix = month == 0 ? "Tum_Yil" : month.ToString("D2");

                string lastDir = dbService?.GetSetting("LastExportDirectory", null);
                var sfd = new SaveFileDialog
                {
                    InitialDirectory = (!string.IsNullOrEmpty(lastDir) && System.IO.Directory.Exists(lastDir)) ? lastDir : Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                    FileName = $"ZKTeco_Gece_Gunduz_Mesai_Raporu_{year}_{monthSuffix}.xlsx"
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
                                    PopulateMonthlyExcelSheet(ws, grp);
                                }
                            }
                            else
                            {
                                var worksheet = workbook.Worksheets.Add("Mesai ve Gece Ayrımı");
                                PopulateMonthlyExcelSheet(worksheet, ReportList);
                            }

                            workbook.SaveAs(sfd.FileName);
                            try { dbService?.SetSetting("LastExportDirectory", System.IO.Path.GetDirectoryName(sfd.FileName)); } catch {}
                        }

                        MessageBox.Show(string.Format(LocalizationService.Get("Msg_ExcelExportSuccess"), sfd.FileName), LocalizationService.Get("MsgTitle_Success"), MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        Logger.LogException("BtnExportMonthlyReport_Click Save", ex);
                        MessageBox.Show("Excel oluşturma hatası: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException("BtnExportMonthlyReport_Click Outer", ex);
            }
        }`;

// Replace BtnExportDailyAttendance_Click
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

// Find indices for replacements
const idxMonthlyStart = content.indexOf('private void BtnExportMonthlyReport_Click');
const idxMonthlyEnd = content.indexOf('private void BtnExportExcel_Click');

if (idxMonthlyStart !== -1 && idxMonthlyEnd !== -1) {
    content = content.slice(0, idxMonthlyStart) + newExportMonthly + '\n\n' + content.slice(idxMonthlyEnd);
    console.log('Replaced BtnExportMonthlyReport_Click');
}

const idxDailyStart = content.indexOf('private void BtnExportDailyAttendance_Click');
const idxDailyEnd = content.indexOf('private void BtnExportEmpDetail_Click');

if (idxDailyStart !== -1 && idxDailyEnd !== -1) {
    content = content.slice(0, idxDailyStart) + newExportDaily + '\n\n' + content.slice(idxDailyEnd);
    console.log('Replaced BtnExportDailyAttendance_Click');
}

// Add helper methods right before the closing class brace
const lastBrace = content.lastIndexOf('}');
content = content.slice(0, lastBrace) + helperMethods + '\n}\n';
console.log('Added helper methods');

fs.writeFileSync(path, content, 'utf8');
console.log('MainWindow.xaml.cs updated successfully!');
