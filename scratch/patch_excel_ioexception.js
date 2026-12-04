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

// 1. Monthly Save
const tgt1 = `                    catch (Exception ex)
                    {
                        Logger.LogException("BtnExportMonthlyReport_Click Save", ex);
                        MessageBox.Show("Excel oluşturma hatası: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    }`;

const rep1 = `                    catch (System.IO.IOException ioEx)
                    {
                        Logger.Log("BtnExportMonthlyReport_Click Save: Dosya başka bir programda açık. (" + ioEx.Message + ")");
                        string msg = LocalizationService.CurrentLanguage == "en" 
                            ? "The Excel file is currently open in Microsoft Excel or another program.\\nPlease close the file and try exporting again." 
                            : "Excel dosyası şu anda Microsoft Excel veya başka bir programda açık olduğundan üzerine yazılamadı!\\n\\nLütfen açık olan Excel dosyasını kapatıp tekrar dışa aktarınız.";
                        MessageBox.Show(msg, LocalizationService.Get("MsgTitle_Warning"), MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    catch (Exception ex)
                    {
                        Logger.LogException("BtnExportMonthlyReport_Click Save", ex);
                        MessageBox.Show("Excel oluşturma hatası: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    }`;

// 2. All Logs Save
const tgt2 = `                    catch (Exception ex)
                    {
                        Logger.LogException("BtnExportAllLogs_Click", ex);
                        MessageBox.Show("Excel hatası: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    }`;

const rep2 = `                    catch (System.IO.IOException ioEx)
                    {
                        Logger.Log("BtnExportAllLogs_Click: Dosya açık. (" + ioEx.Message + ")");
                        string msg = LocalizationService.CurrentLanguage == "en" 
                            ? "The Excel file is currently open in Microsoft Excel or another program.\\nPlease close the file and try exporting again." 
                            : "Excel dosyası şu anda Microsoft Excel veya başka bir programda açık olduğundan üzerine yazılamadı!\\n\\nLütfen açık olan Excel dosyasını kapatıp tekrar dışa aktarınız.";
                        MessageBox.Show(msg, LocalizationService.Get("MsgTitle_Warning"), MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    catch (Exception ex)
                    {
                        Logger.LogException("BtnExportAllLogs_Click", ex);
                        MessageBox.Show("Excel hatası: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    }`;

// 3. Single Emp Save
const tgt3 = `                    catch (Exception ex)
                    {
                        Logger.LogException("BtnExportSingleEmpExcel_Click", ex);
                        MessageBox.Show("Excel oluşturma hatası: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    }`;

const rep3 = `                    catch (System.IO.IOException ioEx)
                    {
                        Logger.Log("BtnExportSingleEmpExcel_Click: Dosya açık. (" + ioEx.Message + ")");
                        string msg = LocalizationService.CurrentLanguage == "en" 
                            ? "The Excel file is currently open in Microsoft Excel or another program.\\nPlease close the file and try exporting again." 
                            : "Excel dosyası şu anda Microsoft Excel veya başka bir programda açık olduğundan üzerine yazılamadı!\\n\\nLütfen açık olan Excel dosyasını kapatıp tekrar dışa aktarınız.";
                        MessageBox.Show(msg, LocalizationService.Get("MsgTitle_Warning"), MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    catch (Exception ex)
                    {
                        Logger.LogException("BtnExportSingleEmpExcel_Click", ex);
                        MessageBox.Show("Excel oluşturma hatası: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    }`;

// 4. Daily Save
const tgt4 = `                    catch (Exception ex)
                    {
                        Logger.LogException("BtnExportDailyAttendance_Click Save", ex);
                        MessageBox.Show("Excel oluşturma hatası: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    }`;

const rep4 = `                    catch (System.IO.IOException ioEx)
                    {
                        Logger.Log("BtnExportDailyAttendance_Click Save: Dosya açık. (" + ioEx.Message + ")");
                        string msg = LocalizationService.CurrentLanguage == "en" 
                            ? "The Excel file is currently open in Microsoft Excel or another program.\\nPlease close the file and try exporting again." 
                            : "Excel dosyası şu anda Microsoft Excel veya başka bir programda açık olduğundan üzerine yazılamadı!\\n\\nLütfen açık olan Excel dosyasını kapatıp tekrar dışa aktarınız.";
                        MessageBox.Show(msg, LocalizationService.Get("MsgTitle_Warning"), MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    catch (Exception ex)
                    {
                        Logger.LogException("BtnExportDailyAttendance_Click Save", ex);
                        MessageBox.Show("Excel oluşturma hatası: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    }`;

code = normRep(code, tgt1, rep1);
code = normRep(code, tgt2, rep2);
code = normRep(code, tgt3, rep3);
code = normRep(code, tgt4, rep4);

fs.writeFileSync('C:/Users/SaidNurs/Desktop/v5/zkteco/MainWindow.xaml.cs', code, 'utf8');
console.log('Successfully handled IOException for all Excel exports.');
