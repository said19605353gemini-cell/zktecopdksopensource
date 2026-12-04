const fs = require('fs');
let code = fs.readFileSync('C:/Users/SaidNurs/Desktop/v5/zkteco/MainWindow.xaml.cs', 'utf8');

function normRep(str, tgt, rep) {
    const normStr = str.replace(/\r\n/g, '\n');
    const normTgt = tgt.replace(/\r\n/g, '\n');
    const normRep = rep.replace(/\r\n/g, '\n');
    if (!normStr.includes(normTgt)) throw new Error('Target not found: ' + normTgt.substring(0, 40));
    const res = normStr.replace(normTgt, normRep);
    return str.includes('\r\n') ? res.replace(/\n/g, '\r\n') : res;
}

// 1. In MainWindow ctor:
const oldCtor = `                InitDateComboboxes();
                SyncCalendarToLatestLogDate(false);
                RefreshAllData();
                RestoreSavedLanguageAndCountry();`;

const newCtor = `                RestoreSavedLanguageAndCountry(skipCalculation: true);
                InitDateComboboxes();
                SyncCalendarToLatestLogDate(false);
                RefreshAllData();`;

code = normRep(code, oldCtor, newCtor);

// 2. In InitDateComboboxes:
// Unhook SelectionChanged until after initialization
const oldInitDate = `            cbReportYear.SelectionChanged += CbReportDate_SelectionChanged;
            cbReportMonth.SelectionChanged += CbReportDate_SelectionChanged;

            // Varsayılan Başlangıç ve Bitiş Tarihleri (Bugün)
            if (dpStartDate != null) dpStartDate.SelectedDate = DateTime.Today;
            if (dpEndDate != null) dpEndDate.SelectedDate = DateTime.Today;

            // Eğer veritabanında daha önce kaydedilmiş loglar varsa takvimi son hareket tarihine göre güncelle
            SyncCalendarToLatestLogDate(false);

            LoadGroupFilter();
            LoadEmploymentTypeFilter();`;

const newInitDate = `            // Varsayılan Başlangıç ve Bitiş Tarihleri (Bugün)
            if (dpStartDate != null) dpStartDate.SelectedDate = DateTime.Today;
            if (dpEndDate != null) dpEndDate.SelectedDate = DateTime.Today;

            LoadGroupFilter();
            LoadEmploymentTypeFilter();

            // Yıl ve Ay Değişiminde Otomatik Rapor Hesaplama Handler'larını en son bağla
            cbReportYear.SelectionChanged += CbReportDate_SelectionChanged;
            cbReportMonth.SelectionChanged += CbReportDate_SelectionChanged;`;

code = normRep(code, oldInitDate, newInitDate);

// 3. In RestoreSavedLanguageAndCountry: add skipCalculation parameter
const oldRestoreSig = `private void RestoreSavedLanguageAndCountry()`;
const newRestoreSig = `private void RestoreSavedLanguageAndCountry(bool skipCalculation = false)`;
code = normRep(code, oldRestoreSig, newRestoreSig);

const oldRestoreEnd = `                ApplyLocalization();
                CalculateShiftReport();
            }
            catch (Exception ex)`;

const newRestoreEnd = `                ApplyLocalization();
                if (!skipCalculation)
                {
                    CalculateShiftReport();
                }
            }
            catch (Exception ex)`;
code = normRep(code, oldRestoreEnd, newRestoreEnd);

fs.writeFileSync('C:/Users/SaidNurs/Desktop/v5/zkteco/MainWindow.xaml.cs', code, 'utf8');
console.log('Successfully optimized startup flow in MainWindow.xaml.cs!');
