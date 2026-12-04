using System;
using System.Collections.Generic;

namespace ZkPdksApp
{
    public static partial class LocalizationService
    {
        private static void Set(string key, string tr, string en, string de, string ru, string ar, string ku, string zh, string es, string fr)
        {
            Translations["tr"][key] = tr;
            Translations["en"][key] = en;
            Translations["de"][key] = de;
            Translations["ru"][key] = ru;
            Translations["ar"][key] = ar;
            Translations["ku"][key] = ku;
            Translations["zh"][key] = zh;
            Translations["es"][key] = es;
            Translations["fr"][key] = fr;
        }

        private static void RegisterExtendedTranslations()
        {
            // Ensure all 9 dictionaries exist
            string[] langs = { "tr", "en", "de", "ru", "ar", "ku", "zh", "es", "fr" };
            foreach (var l in langs)
            {
                if (!Translations.ContainsKey(l))
                    Translations[l] = new Dictionary<string, string>();
            }

            // 1. Eksik veya düzeltilmesi gereken temel anahtarlar
            Set("Country_ES",
                "İspanya (Madrid)", "Spain (Madrid)", "Spanien (Madrid)", "Испания (Мадрид)",
                "إسبانيا (مدريد)", "Spanya (Madrid)", "西班牙 (马德里)", "España (Madrid)", "Espagne (Madrid)");

            Translations["ku"]["Col_Shift"] = "Nobet";
            Translations["ku"]["Country_NL"] = "Holenda (Amsterdam)";
            Translations["ku"]["Country_DE"] = "Almanya";

            Set("LogType_OtOut",
                "Fazla Mesai Çıkışı", "Overtime Out", "Überstunden Ende", "Выход с переработки",
                "خروج إضافي", "Derketina Zêdekarî", "加班签退", "Salida horas extras", "Fin d'heures supp.");

            Set("BtnInternetTime",
                "Canlı Tarih / Saat", "Live Date / Time", "Live-Datum / Zeit", "Онлайн-время",
                "التاريخ والوقت المباشر", "Dem û Dîroka Zindî", "实时日期/时间", "Fecha/Hora en vivo", "Heure en direct");

            Set("BtnUpdateHolidays",
                "Tatilleri Güncelle", "Update Holidays", "Feiertage laden", "Обновить праздники",
                "تحديث العطلات", "Betlaneyan Nû Bike", "更新节假日", "Actualizar festivos", "Maj jours fériés");

            // Eksik Help* anahtarları (özellikle zh, es, fr ve kalanlar için tam eşitlik)
            Set("HelpTitle_DeviceClock",
                "1. Cihaz Saati (RTC) Ülkesi", "1. Device Clock (RTC) Country", "1. Geräteuhr-Land (RTC)", "1. Страна часов устройства (RTC)",
                "1. دولة ساعة الجهاز (RTC)", "1. Welatê Saeta Amûrê (RTC)", "1. 设备时钟 (RTC) 国家/时区", "1. País del reloj del terminal (RTC)", "1. Pays de l'horloge (RTC)");
            Set("HelpDesc_DeviceClock",
                "ZKTeco cihazının dahili saatini (RTC) internetten alınan atomik zamana göre bu ülkenin saat dilimine ayarlar.",
                "Sets the ZKTeco terminal hardware clock (RTC) to the internet time of the selected country.",
                "Stellt die Hardware-Uhr (RTC) des ZKTeco-Terminals auf die Internetzeit des gewählten Landes ein.",
                "Устанавливает аппаратные часы (RTC) терминала ZKTeco по точному времени выбранной страны.",
                "يضبط الساعة الداخلية لجهاز ZKTeco وفق التوقيت الرسمي للبلد المحدد.",
                "Saeta navxweyî ya amûra ZKTeco li gorî dema înternetê ya welatê bijartî saz dike.",
                "根据所选国家的网络标准时间同步校准 ZKTeco 考勤机的硬件时钟 (RTC)。",
                "Ajusta el reloj interno (RTC) del terminal ZKTeco a la hora oficial por internet del país seleccionado.",
                "Règle l'horloge interne (RTC) du terminal ZKTeco sur l'heure Internet officielle du pays sélectionné.");
            Set("HelpTip_DeviceClock",
                "Farklı ülkelerdeki şubeler için arayüz dilini değiştirmeden buradan saat dilimi seçebilirsiniz.",
                "Choose any branch country here without changing the interface language.",
                "Wählen Sie hier ein beliebiges Land für Auslandsfilialen, ohne die Programmsprache zu ändern.",
                "Можно выбрать любой часовой пояс филиала без смены языка интерфейса.",
                "يمكنك اختيار توقيت أي فرع خارجي دون تغيير لغة البرنامج.",
                "Hûn dikarin bêyî guherandina zimanê bernameyê saeta her welatî hilbijêrin.",
                "无需更改软件界面语言即可为海外分公司设备设置对应时区。",
                "Puede seleccionar el huso horario de cualquier sucursal sin cambiar el idioma.",
                "Vous pouvez choisir le fuseau d'une filiale sans changer la langue de l'interface.");

            Set("HelpTitle_Holidays",
                "2. Resmi Tatilleri Güncelleme Ülkesi", "2. Public Holidays Country", "2. Feiertags-Land", "2. Страна праздников",
                "2. دولة العطلات الرسمية", "2. Welatê Betlaneyên Fermî", "2. 法定节假日国家", "2. País de días festivos", "2. Pays des jours fériés");
            Set("HelpDesc_Holidays",
                "Puantaj hesaplamalarında kullanılan resmi ve dini tatil günlerini seçilen ülke için Nager.Date API üzerinden indirir.",
                "Downloads official public holidays for the selected country via Nager.Date API and applies holiday multipliers.",
                "Lädt die gesetzlichen Feiertage des gewählten Landes über Nager.Date herunter.",
                "Загружает государственные праздники выбранной страны из API для расчета коэффициентов.",
                "يقوم بتنزيل العطلات الرسمية للبلد المحدد وتطبيق مضاعفات العمل الإضافي عليها.",
                "Betlaneyên fermî yên welatê bijartî dadixîne û li hesabê zêdekarîyê zêde dike.",
                "从国际节假日库下载所选国家的法定节假日并自动应用于考勤倍率计算。",
                "Descarga los días festivos oficiales del país seleccionado y los aplica al cálculo de horas extras.",
                "Télécharge les jours fériés officiels du pays choisi pour le décompte des majorations.");
            Set("HelpTip_Holidays",
                "Her yıl başında tatilleri güncellemek doğru bordro çarpanları için önerilir.",
                "Update holidays at the start of each year for accurate payroll multipliers.",
                "Aktualisieren Sie Feiertage jährlich für korrekte Zuschlagsberechnungen.",
                "Обновляйте список праздников в начале каждого года.",
                "يُوصى بتحديث العطلات في بداية كل عام.",
                "Tê pêşniyarkirin ku her serê salê betlaneyan nû bikin.",
                "建议在每年年初点击更新一次法定节假日数据。",
                "Se recomienda actualizar los festivos al inicio de cada año.",
                "Il est conseillé d'actualiser les jours fériés au début de chaque année.");

            Set("HelpTitle_Calendar",
                "3. Takvim & Canlı Saat Odaklama Ülkesi", "3. Calendar & Live Clock Country", "3. Kalender- & Live-Uhr-Land", "3. Страна календаря",
                "3. دولة التقويم والساعة", "3. Welatê Salname û Saeta Zindî", "3. 日历与实时时钟国家", "3. País de calendario y reloj", "3. Pays du calendrier");
            Set("HelpDesc_Calendar",
                "Ana ekrandaki canlı tarih/saat butonunu ve rapor dönemini seçilen ülkenin yerel tarihine göre odaklar.",
                "Focuses the live clock button and report calendar on the current date of the selected country.",
                "Richtet die Live-Uhr und den Berichtszeitraum am aktuellen Datum des gewählten Landes aus.",
                "Синхронизирует кнопку живого времени и фильтр периода с датой выбранной страны.",
                "يضبط زر الوقت المباشر وفترة التقرير حسب التاريخ الحالي للبلد المحدد.",
                "Bişkojka saeta zindî û salnameyê li gorî dîroka welatê bijartî saz dike.",
                "将主界面实时时钟和报表期间定位至所选国家的当前日期与时间。",
                "Enfoca el botón de hora en vivo y el calendario al día actual del país elegido.",
                "Aligne l'horloge en direct et la période du rapport sur la date du pays choisi.");
            Set("HelpTip_Calendar",
                "Saat farkı olan uluslararası şubelerde doğru günü tek tıkla yakalamanızı sağlar.",
                "Helps match the active workday accurately across time zones.",
                "Hilft bei Zeitzonenunterschieden sofort den richtigen Arbeitstag zu wählen.",
                "Помогает мгновенно переключиться на дату зарубежного филиала.",
                "يساعد في مطابقة اليوم الصحيح عبر المناطق الزمنية.",
                "Li şaxên navneteweyî roja rast bi yek klîkê nîşan dide.",
                "跨时区管理海外工厂时可一键对齐当地日期。",
                "Permite ajustar el día correcto con un solo clic entre zonas horarias.",
                "Permet de caler la journée exacte en un clic selon le fuseau horaire.");

            Set("HelpTitle_RefreshDb",
                "Veritabanını Yenile", "Refresh Database", "Datenbank aktualisieren", "Обновить базу данных",
                "تحديث قاعدة البيانات", "Daneyan Nû Bike", "刷新数据库", "Actualizar base de datos", "Actualiser la base");
            Set("HelpDesc_RefreshDb",
                "Yerel SQLite veritabanındaki en güncel geçiş kayıtlarını ve personel bilgilerini yeniden yükler.",
                "Reloads the latest attendance logs and employee profiles from the local database.",
                "Lädt die neuesten Buchungsprotokolle und Mitarbeiterdaten aus der Datenbank neu.",
                "Повторно загружает актуальные логи и карточки сотрудников из базы данных.",
                "يعيد تحميل أحدث سجلات الحضور وبيانات الموظفين من قاعدة البيانات.",
                "Tomarên herî dawî û agahiyên karmendan ji daneyê nû ve bar dike.",
                "从本地数据库重新读取最新的考勤记录和员工档案数据。",
                "Recarga los registros de asistencia y empleados más recientes desde la base de datos.",
                "Recharge les derniers pointages et fiches employés depuis la base de données.");

            Set("HelpTitle_ExportAllLogs",
                "Logları Excel'e Aktar", "Export Logs to Excel", "Buchungen als Excel", "Экспорт логов в Excel",
                "تصدير السجلات إلى Excel", "Tomaran Veguhezîne Excel", "导出记录到 Excel", "Exportar registros a Excel", "Exporter pointages Excel");
            Set("HelpDesc_ExportAllLogs",
                "Filtrelenmiş ham geçiş (parmak izi / kart / yüz) kayıtlarını Excel dosyası olarak kaydeder.",
                "Exports the filtered raw punch records (finger/card/face) to an Excel file.",
                "Exportiert die gefilterten Rohbuchungen als Excel-Datei.",
                "Сохраняет отфильтрованные сырые отметки в файл Excel.",
                "يصدر سجل البصمات والبطاقات المصفى إلى ملف Excel.",
                "Tomarên ketin û derketinê yên parzûnkirî wekî pelê Excel tomar dike.",
                "将筛选后的原始打卡记录（指纹/刷卡/人脸）导出为 Excel 表格。",
                "Exporta los registros brutos filtrados (huella/tarjeta/rostro) a un archivo Excel.",
                "Exporte les pointages bruts filtrés vers un fichier Excel.");

            // Kalan Help dialog başlık ve açıklamaları (MainWindow.xaml.cs içinde hardcode olanlar)
            Set("HelpTitle_Language",
                "Dil Seçimi", "Language Selection", "Sprachauswahl", "Выбор языка",
                "اختيار اللغة", "Hilbijartina Ziman", "界面语言选择", "Selección de idioma", "Choix de la langue");
            Set("HelpDesc_Language",
                "Tüm menüleri, tabloları, raporları ve yardım kılavuzlarını tek tıkla seçtiğiniz dile çevirir.",
                "Translates all menus, tables, reports, and help guides into your selected language instantly.",
                "Übersetzt alle Menüs, Tabellen, Berichte und Hilfetexte sofort in die gewählte Sprache.",
                "Мгновенно переводит все меню, таблицы, отчеты и справку на выбранный язык.",
                "يترجم جميع القوائم والجداول والتقارير وأدلة المساعدة فوراً إلى اللغة المختارة.",
                "Hemû menû, tablo, rapor û rêberan di heman kêliyê de vediguherîne zimanê bijartî.",
                "一键将所有菜单、表格、报表及帮助说明动态切换为所选语言。",
                "Traduce todos los menús, tablas, informes y guías de ayuda al idioma seleccionado al instante.",
                "Traduit instantanément tous les menus, tableaux, rapports et aides dans la langue choisie.");

            Set("HelpTitle_KpiConnection",
                "Cihaz ve Ağ Durumu", "Device & Network Status", "Geräte- & Netzwerkstatus", "Состояние устройства и сети",
                "حالة الجهاز والشبكة", "Rewşa Amûr û Torê", "设备与网络状态", "Estado de terminal y red", "État terminal & réseau");
            Set("HelpDesc_KpiConnection",
                "Biyometrik PDKS cihazı ile bilgisayar arasındaki TCP/IP bağlantısının aktif olup olmadığını canlı gösterir.",
                "Shows whether the TCP/IP network connection to the ZKTeco terminal is active.",
                "Zeigt live an, ob die TCP/IP-Verbindung zum ZKTeco-Terminal aktiv ist.",
                "Показывает состояние TCP/IP-подключения к биометрическому терминалу в реальном времени.",
                "يعرض حالة الاتصال الشبكي الفعلي مع جهاز البصمة.",
                "Nîşan dide ka girêdana TCP/IP bi amûra ZKTeco re çalak e yan na.",
                "实时显示电脑与 ZKTeco 考勤机之间的网络连接状态。",
                "Muestra en vivo si la conexión TCP/IP con el terminal ZKTeco está activa.",
                "Affiche en direct si la connexion TCP/IP au terminal ZKTeco est active.");

            Set("HelpTitle_KpiDeviceTime",
                "Cihaz Saati (RTC)", "Device Clock (RTC)", "Gerätezeit (RTC)", "Часы устройства (RTC)",
                "ساعة الجهاز (RTC)", "Saeta Amûrê (RTC)", "设备时间 (RTC)", "Reloj del terminal (RTC)", "Horloge du terminal (RTC)");
            Set("HelpDesc_KpiDeviceTime",
                "Bağlı terminalin iç donanım saatini gösterir. Yanındaki senkron ikonu ile canlı saate eşitleyebilirsiniz.",
                "Displays the terminal's internal hardware clock. Click the sync button beside it to match live time.",
                "Zeigt die interne Uhr des Terminals. Mit dem Sync-Symbol daneben können Sie die Zeit abgleichen.",
                "Отображает внутренние часы терминала. Кнопка рядом синхронизирует время.",
                "يعرض الساعة الداخلية للجهاز مع زر لمزامنتها مع الوقت المباشر.",
                "Saeta navxweyî ya amûrê nîşan dide. Bi bişkoja kêlekê re dikarin hevdem bikin.",
                "显示考勤机内部硬件时钟，点击旁边的同步图标即可与标准时间校准。",
                "Muestra el reloj interno del dispositivo. Pulse el icono al lado para sincronizarlo.",
                "Affiche l'horloge interne du terminal. Cliquez sur l'icône à côté pour synchroniser.");

            Set("HelpTitle_KpiEmpCount",
                "Toplam Personel", "Total Personnel", "Mitarbeiter Gesamt", "Всего сотрудников",
                "إجمالي الموظفين", "Tevahiya Karmendan", "员工总数", "Total de personal", "Effectif total");
            Set("HelpDesc_KpiEmpCount",
                "Veritabanında kayıtlı tüm kadrolu ve taşeron personellerin toplam sayısını gösterir.",
                "Shows the total number of registered employees and subcontractors in the database.",
                "Zeigt die Gesamtanzahl aller registrierten Mitarbeiter und Subunternehmer.",
                "Показывает общее количество зарегистрированных сотрудников и подрядчиков в базе.",
                "يعرض العدد الإجمالي لجميع الموظفين والمتعاقدين المسجلين.",
                "Hejmara giştî ya karmend û taşeronên tomarkirî nîşan dide.",
                "汇总显示数据库中已登记的所有在册及外包员工人数。",
                "Muestra el número total de empleados y subcontratistas registrados.",
                "Affiche le nombre total d'employés et de sous-traitants enregistrés.");

            Set("HelpTitle_KpiTotalOt",
                "Toplam Fazla Mesai", "Total Overtime", "Überstunden Gesamt", "Всего переработок",
                "إجمالي العمل الإضافي", "Zêdekarîya Giştî", "核准加班总计", "Total horas extras", "Total heures supp.");
            Set("HelpDesc_KpiTotalOt",
                "Seçili dönem ve filtreler için onaylanmış toplam fazla mesai süresini gösterir.",
                "Shows total approved overtime hours for the selected period and active filters.",
                "Zeigt die gesamten genehmigten Überstunden für den gewählten Zeitraum und Filter.",
                "Показывает суммарные подтвержденные переработки за выбранный период.",
                "يعرض إجمالي ساعات العمل الإضافي المعتمدة للفترة المحددة.",
                "Demjima zêdekarîya erêkirî ya ji bo serdema bijartî nîşan dide.",
                "显示当前筛选期间内已核准的加班总时长。",
                "Muestra el total de horas extras aprobadas para el periodo y filtros activos.",
                "Indique le total des heures supplémentaires validées pour la période.");

            Set("HelpTitle_KpiSatHours",
                "Cumartesi Çalışması", "Saturday Work Hours", "Samstagsarbeit", "Работа в субботу",
                "العمل يوم السبت", "Xebata Şemiyê", "周六工作时长", "Trabajo en sábado", "Travail du samedi");
            Set("HelpDesc_KpiSatHours",
                "Filtrelenen dönemdeki Cumartesi günlerine ait net çalışma saatleri toplamını gösterir.",
                "Shows total net hours worked on Saturdays during the selected period.",
                "Zeigt die gesamten Netto-Arbeitsstunden an Samstagen im gewählten Zeitraum.",
                "Показывает сумму часов, отработанных в субботу за выбранный период.",
                "يعرض إجمالي ساعات العمل الصافية في أيام السبت.",
                "Tevahiya demjimêrên xebata rojan Şemiyan nîşan dide.",
                "统计所选期间内周六的净工作小时总数。",
                "Muestra el total de horas trabajadas en sábados dentro del periodo seleccionado.",
                "Affiche le total des heures travaillées les samedis sur la période.");

            Set("HelpTitle_KpiSunHours",
                "Pazar & Resmi Tatil", "Sunday & Holidays", "Sonntag & Feiertage", "Воскресенье и праздники",
                "الأحد والعطلات", "Yekşem & Betlane", "周日与节假日", "Domingos y festivos", "Dimanches & fériés");
            Set("HelpDesc_KpiSunHours",
                "Filtrelenen dönemdeki Pazar günleri ve resmi tatillerde yapılan toplam çalışma saatini gösterir.",
                "Shows total hours worked on Sundays and official public holidays.",
                "Zeigt die gesamten Arbeitsstunden an Sonntagen und gesetzlichen Feiertagen.",
                "Показывает сумму часов, отработанных в воскресные и праздничные дни.",
                "يعرض إجمالي ساعات العمل في أيام الأحد والعطلات الرسمية.",
                "Tevahiya demjimêrên xebata Yekşem û betlaneyên fermî nîşan dide.",
                "统计所选期间内周日及法定节假日的净工作小时总数。",
                "Muestra el total de horas trabajadas en domingos y días festivos oficiales.",
                "Affiche le total des heures travaillées les dimanches et jours fériés.");

            Set("HelpTitle_LogSearchUser",
                "Personel ID / İsim Arama", "Search Staff ID / Name", "Mitarbeiter-ID / Name suchen", "Поиск по ID / ФИО",
                "البحث بالرقم أو الاسم", "Lêgerîna ID / Nav", "按工号或姓名搜索", "Buscar por ID o Nombre", "Recherche ID / Nom");
            Set("HelpDesc_LogSearchUser",
                "Ham geçiş kayıtları içinde Personel ID veya Ad Soyad yazarak anlık filtreleme yapar.",
                "Filters raw attendance punches immediately by employee ID or full name.",
                "Filtert Rohbuchungen sofort nach Mitarbeiter-ID oder Name.",
                "Мгновенно фильтрует сырые отметки по табельному номеру или имени.",
                "يبحث فوراً في السجلات الخام برقم الموظف أو الاسم.",
                "Di tomarên ketin/derketinê de bi ID an navê karmendî lêgerînê dike.",
                "在原始打卡流水记录中按工号或姓名实时筛选。",
                "Filtra instantáneamente los fichajes por ID o nombre del empleado.",
                "Filtre instantanément les pointages bruts par matricule ou nom.");

            Set("HelpTitle_LogSearchTc",
                "T.C. / Kimlik No Arama", "National ID Search", "Ausweis-/Steuer-ID Suche", "Поиск по ИИН / Паспорту",
                "البحث برقم الهوية", "Lêgerîna Hejmara Nasnameyê", "按身份证号搜索", "Buscar por DNI / ID", "Recherche N° ID");
            Set("HelpDesc_LogSearchTc",
                "Ham geçiş loglarında kayıtlı kimlik numarasına göre hızlı arama yapar.",
                "Filters raw punch logs by national / ID number.",
                "Filtert Rohbuchungen nach der Ausweis-/Steuernummer.",
                "Фильтрует записи по номеру удостоверения / СНИЛС.",
                "يبحث في السجلات حسب رقم الهوية الوطنية.",
                "Li gorî hejmara nasnameyê di tomaran de lêgerînê dike.",
                "按员工身份证号或登记证件号快速筛选打卡记录。",
                "Filtra los fichajes brutos por número de identificación nacional.",
                "Filtre les pointages bruts selon le numéro d'identité.");

            Set("HelpTitle_LogTypeFilter",
                "İşlem Tipi Filtresi", "Punch Direction Filter", "Buchungsart-Filter", "Фильтр типа отметки",
                "فلتر نوع الحركة", "Parzûna Cureyê Tevgerê", "打卡类型筛选", "Filtro de tipo de fichaje", "Filtre type de pointage");
            Set("HelpDesc_LogTypeFilter",
                "Giriş, Çıkış, Mola ve Fazla Mesai hareketlerini ayrı ayrı incelemenizi sağlar.",
                "Filters punches by Check-In, Check-Out, Break, or Overtime actions.",
                "Filtert Buchungen nach Kommen, Gehen, Pause oder Überstunden.",
                "Фильтрует отметки по входу, выходу, перерыву и переработке.",
                "يصفي السجلات حسب الدخول والخروج والاستراحة والعمل الإضافي.",
                "Ketin, Derketin, Bêhnvedan û Zêdekariyê ji hev vediqetîne.",
                "按上班、下班、休息或加班状态分类筛选打卡流水。",
                "Filtra por Entrada, Salida, Descanso o Horas Extras.",
                "Filtre les pointages par Entrée, Sortie, Pause ou Heures Supp.");

            Set("HelpTitle_LogVerifyFilter",
                "Doğrulama Türü Filtresi", "Verification Mode Filter", "Verifizierungsart-Filter", "Фильтр способа проверки",
                "فلتر طريقة التحقق", "Parzûna Rêbaza Verastkirinê", "验证方式筛选", "Filtro modo de verificación", "Filtre mode de validation");
            Set("HelpDesc_LogVerifyFilter",
                "Parmak izi, RFID Kart, Yüz Tanıma veya Şifre ile yapılan geçişleri ayırır.",
                "Separates punches made via Fingerprint, RFID Card, Face Recognition, or Password.",
                "Trennt Buchungen per Fingerabdruck, RFID-Karte, Gesichtserkennung oder Passwort.",
                "Разделяет отметки по отпечатку, карте RFID, лицу или паролю.",
                "يفصل السجلات حسب البصمة أو البطاقة أو الوجه أو كلمة المرور.",
                "Ketinên bi tilî, kart, rû an şîfreyê ji hev cihê dike.",
                "区分并筛选指纹、刷卡、人脸或密码验证的打卡记录。",
                "Separa fichajes realizados por huella, tarjeta, rostro o contraseña.",
                "Sépare les pointages par empreinte, badge RFID, visage ou mot de passe.");

            Set("HelpTitle_LogDateFilter",
                "Tarih Filtresi", "Date Filter", "Datumsfilter", "Фильтр по дате",
                "فلتر التاريخ", "Parzûna Dîrokê", "日期筛选", "Filtro de fecha", "Filtre de date");
            Set("HelpDesc_LogDateFilter",
                "Belirli bir güne ait tüm cihaz basım hareketlerini gösterir.",
                "Displays all device punch records belonging to a specific calendar date.",
                "Zeigt alle Terminalbuchungen für ein bestimmtes Datum an.",
                "Показывает все отметки с устройства за выбранный календарный день.",
                "يعرض جميع حركات البصمة الخاصة بتاريخ محدد.",
                "Hemû ketin û derketinên rojeke diyarkirî nîşan dide.",
                "仅显示选定日期当天的全部设备打卡流水。",
                "Muestra todos los registros de terminal de un día específico.",
                "Affiche tous les pointages d'une date spécifique.");

            Set("HelpTitle_CardSearchName",
                "Personel Kartı İsim Araması", "Search Staff Card by Name", "Mitarbeiterkarte per Name", "Поиск карточки по ФИО",
                "بحث بطاقة الموظف بالاسم", "Lêgerîna Qerta Karmend bi Nav", "按姓名检索员工卡", "Buscar ficha por nombre", "Recherche fiche par nom");
            Set("HelpDesc_CardSearchName",
                "Özet panelinde incelemek istediğiniz personeli adını veya sicil numarasını yazarak hızlıca bulur.",
                "Quickly finds the employee you want to inspect by name or badge ID.",
                "Findet den gewünschten Mitarbeiter schnell über Name oder ID.",
                "Быстро находит карточку сотрудника по имени или табельному номеру.",
                "يبحث بسرعة عن الموظف المطلوب بالاسم أو الرقم.",
                "Bi nivîsandina nav an ID re qerta karmendî bi lez dibîne.",
                "通过输入姓名或工号快速定位要查看个人月度详情的员工。",
                "Encuentra rápidamente al empleado por su nombre o número de identificación.",
                "Trouve rapidement le salarié par nom ou matricule.");

            Set("HelpTitle_CardSearchTc",
                "Personel Kartı Kimlik No Araması", "Search Staff Card by ID No", "Mitarbeiterkarte per Ausweis-Nr.", "Поиск карточки по номеру",
                "بحث البطاقة برقم الهوية", "Lêgerîna Qertê bi Nasnameyê", "按证件号检索员工卡", "Buscar ficha por DNI / ID", "Recherche fiche par N° ID");
            Set("HelpDesc_CardSearchTc",
                "11 haneli T.C. / kimlik numarası ile personelin 360 derece puantaj kartını açar.",
                "Finds and displays an employee's detailed attendance card by their ID number.",
                "Findet die detaillierte Mitarbeiterübersicht anhand der Ausweisnummer.",
                "Находит подробную карточку сотрудника по номеру документа.",
                "يعرض بطاقة الموظف التفصيلية باستخدام رقم الهوية.",
                "Bi hejmara nasnameyê qerta hûrgulî ya karmendî vedike.",
                "通过身份证号或证件号快速打开对应员工的考勤统计面板。",
                "Muestra la ficha detallada del empleado mediante su número de documento.",
                "Affiche la fiche détaillée du salarié par son numéro d'identité.");

            Set("HelpTitle_RefreshEmpDetail",
                "Personel Kartını Yenile", "Refresh Staff Card", "Mitarbeiterkarte aktualisieren", "Обновить карточку",
                "تحديث بطاقة الموظف", "Qerta Karmend Nû Bike", "刷新员工详情", "Actualizar ficha", "Actualiser la fiche");
            Set("HelpDesc_RefreshEmpDetail",
                "Seçili personelin en son hareketlerini ve mesai toplamlarını yeniden hesaplar.",
                "Recalculates the selected employee's latest punches and monthly totals.",
                "Berechnet die aktuellen Buchungen und Monatssummen des Mitarbeiters neu.",
                "Пересчитывает последние отметки и итоги выбранного сотрудника.",
                "يعيد حساب أحدث حركات الموظف المحدد وإجماليات الشهر.",
                "Tevger û hesabên herî dawî yên karmendê bijartî nû ve hesab dike.",
                "重新计算当前选中员工的最新考勤明细与汇总数据。",
                "Recalcula los últimos fichajes y totales del empleado seleccionado.",
                "Recalcule les derniers pointages et totaux mensuels du salarié.");

            // 2. Ay İsimleri (1..12) - Windows Kültür Bağımsız
            Set("Month_1", "Ocak", "January", "Januar", "Январь", "يناير", "Rêbendan", "一月", "Enero", "Janvier");
            Set("Month_2", "Şubat", "February", "Februar", "Февраль", "فبراير", "Reşemî", "二月", "Febrero", "Février");
            Set("Month_3", "Mart", "March", "März", "Март", "مارس", "Adar", "三月", "Marzo", "Mars");
            Set("Month_4", "Nisan", "April", "April", "Апрель", "أبريل", "Avrêl", "四月", "Abril", "Avril");
            Set("Month_5", "Mayıs", "May", "Mai", "Май", "مايو", "Gulan", "五月", "Mayo", "Mai");
            Set("Month_6", "Haziran", "June", "Juni", "Июнь", "يونيو", "Pûşper", "六月", "Junio", "Juin");
            Set("Month_7", "Temmuz", "July", "Juli", "Июль", "يوليو", "Tîrmeh", "七月", "Julio", "Juillet");
            Set("Month_8", "Ağustos", "August", "August", "Август", "أغسطس", "Tebax", "八月", "Agosto", "Août");
            Set("Month_9", "Eylül", "September", "September", "Сентябрь", "سبتمبر", "Îlon", "九月", "Septiembre", "Septembre");
            Set("Month_10", "Ekim", "October", "Oktober", "Октябрь", "أكتوبر", "Cotmeh", "十月", "Octubre", "Octobre");
            Set("Month_11", "Kasım", "November", "November", "Ноябрь", "نوفمبر", "Mijdar", "十一月", "Noviembre", "Novembre");
            Set("Month_12", "Aralık", "December", "Dezember", "Декабрь", "ديسمبر", "Kanûn", "十二月", "Diciembre", "Décembre");

            // 3. Veritabanı Standart Değerleri ve Puantaj Durum Metinleri
            Set("EmpStatus_Active", "Aktif", "Active", "Aktiv", "Активен", "نشط", "Çalak", "在职", "Activo", "Actif");
            Set("EmpStatus_Passive", "Pasif (Ayrıldı)", "Inactive (Left)", "Inaktiv (Ausgeschieden)", "Уволен", "غير نشط (غادر)", "Neçalak (Veqetiya)", "离职", "Inactivo (Baja)", "Inactif (Sorti)");
            Set("EmpStatus_OnLeave", "İzinli", "On Leave", "Im Urlaub", "В отпуске", "في إجازة", "Destûrî", "请假", "De permiso", "En congé");

            Set("Grp_General", "Genel", "General", "Allgemein", "Общая", "عام", "Giştî", "综合", "General", "Général");
            Set("Grp_Production", "Üretim", "Production", "Produktion", "Производство", "الإنتاج", "Hilberîn", "生产部", "Producción", "Production");
            Set("Grp_Management", "Yönetim", "Management", "Verwaltung", "Руководство", "الإدارة", "Rêveberî", "管理层", "Dirección", "Direction");
            Set("Grp_OfficeAccounting", "Ofis / Muhasebe", "Office / Accounting", "Büro / Buchhaltung", "Офис / Бухгалтерия", "المكتب / المحاسبة", "Nivîsgeh / Jimêryarî", "财务 / 行政", "Oficina / Contabilidad", "Bureau / Comptabilité");
            Set("Grp_FieldLogistics", "Saha / Sevkiyat", "Field / Logistics", "Außendienst / Versand", "Выезд / Логистика", "الميدان / الشحن", "Qad / Veguhastin", "外勤 / 物流", "Campo / Logística", "Terrain / Logistique");
            Set("Grp_Security", "Güvenlik", "Security", "Sicherheit", "Охрана", "الأمن", "Ewlehî", "安保", "Seguridad", "Sécurité");
            Set("Grp_AssemblyQuality", "Montaj / Kalite", "Assembly / Quality", "Montage / Qualität", "Сборка / Качество", "التركيب / الجودة", "Sazkirin / Kalîte", "装配 / 质检", "Montaje / Calidad", "Montage / Qualité");

            Set("EmpType_Permanent", "Kadrolu", "Permanent", "Festangestellt", "Штатный", "دائم / مثبت", "Kadro", "正式员工", "Fijo", "CDI");
            Set("EmpType_Subcontractor", "Taşeron", "Subcontractor", "Subunternehmer", "Подрядчик", "مقاول فرعي", "Taşeron", "外包人员", "Subcontratado", "Sous-traitant");
            Set("EmpType_Contract", "Sözleşmeli", "Contract", "Befristet", "Контрактник", "بعقد مؤقت", "Peymanî", "合同工", "Contrato temporal", "CDD");
            Set("EmpType_Intern", "Stajyer", "Intern", "Praktikant", "Стажер", "متدرب", "Stajyer", "实习生", "Becario / Prácticas", "Stagiaire");
            Set("EmpType_DailyWage", "Yevmiyeli", "Daily Wage", "Tagelöhner", "Поденщик", "أجر يومي", "Rojane", "日结工", "Jornalero", "Journalier");
            Set("EmpType_Outsource", "Dış Kaynak", "Outsourced", "Extern", "Аутсорсинг", "استعانة خارجية", "Çavkaniya Derve", "劳务派遣", "Externo", "Externe");
            Set("EmpType_Visitor", "Ziyaretçi", "Visitor", "Besucher", "Посетитель", "زائر", "Mêvan", "访客", "Visitante", "Visiteur");

            Set("AllGroupTarget", "Tümü", "All", "Alle", "Все", "الكل", "Hemû", "全部", "Todos", "Tous");
            Set("DefaultEmpPrefix", "Personel {0}", "Employee {0}", "Mitarbeiter {0}", "Сотрудник {0}", "موظف {0}", "Karmend {0}", "员工 {0}", "Empleado {0}", "Employé {0}");
            Set("DefaultShiftStandard", "Firma Standart Mesai", "Company Standard Shift", "Standard-Tagschicht", "Стандартная смена", "الوردية القياسية", "Nobeta Standard", "公司标准班次", "Turno estándar", "Horaire standard");
            Set("DefaultShiftNight", "Gece Vardiyası", "Night Shift", "Nachtschicht", "Ночная смена", "وردية ليلية", "Nobeta Şevê", "夜班", "Turno de noche", "Équipe de nuit");

            // Hesaplanan Puantaj Durum Formatları
            Set("StatusFmt_LimitExceeded",
                "Limit Aşıldı ({0} Onay / {1} İptal)",
                "Limit Exceeded ({0} Appr / {1} Cut)",
                "Limit überschritten ({0} Gen. / {1} Gek.)",
                "Превышен лимит ({0} утв. / {1} откл.)",
                "تجاوز الحد ({0} معتمد / {1} ملغى)",
                "Sînor Derbas Bû ({0} Erê / {1} Betal)",
                "超出上限 (核准 {0} / 扣除 {1})",
                "Límite excedido ({0} Aprob. / {1}Desc.)",
                "Plafond dépassé ({0} Valid. / {1} Rej.)");

            Set("StatusFmt_HolidayWork",
                "{0} Çalışması (Resmi Tatil)",
                "{0} Work (Public Holiday)",
                "{0} Arbeit (Feiertag)",
                "{0} (Праздничная работа)",
                "عمل {0} (عطلة رسمية)",
                "Xebata {0} (Betlaneya Fermî)",
                "{0} 工作 (法定节假日)",
                "Trabajo {0} (Festivo)",
                "Travail {0} (Jour férié)");

            Set("StatusFmt_HolidayOnly",
                "{0} Çalışması",
                "{0} Work",
                "{0} Arbeit",
                "{0} (Работа)",
                "عمل {0}",
                "Xebata {0}",
                "{0} 出勤",
                "Trabajo {0}",
                "Travail {0}");

            Set("StatusFmt_HolidayUnderThreshold",
                "{0} (Eşik Altı)",
                "{0} (Under Threshold)",
                "{0} (Unter Schwelle)",
                "{0} (Ниже порога)",
                "{0} (دون الحد)",
                "{0} (Binê Sînorî)",
                "{0} (未达加班阈值)",
                "{0} (Bajo umbral)",
                "{0} (Sous le seuil)");

            Set("StatusFmt_DayTypeOvertime",
                "{0} Mesaisi",
                "{0} Overtime",
                "{0} Überstunden",
                "{0} Переработка",
                "عمل إضافي ({0})",
                "Zêdekarîya {0}",
                "{0} 加班",
                "Horas extras ({0})",
                "Heures supp. ({0})");

            Set("StatusFmt_IrregularLateEarly",
                "⚠️ Düzensiz: Geç ({0}{1}) & Erken Çıkış ({2} Eksik)",
                "⚠️ Irregular: Late ({0}{1}) & Early Out ({2} Short)",
                "⚠️ Unregelmäßig: Spät ({0}{1}) & Früh ({2} Fehlt)",
                "⚠️ Нарушение: Опозд. ({0}{1}) и Ранний уход (-{2})",
                "⚠️ غير منتظم: تأخير ({0}{1}) وخروج مبكر (نقص {2})",
                "⚠️ Bêrêkûpêk: Dereng ({0}{1}) & Zû Derketin ({2} Kêm)",
                "⚠️ 异常：迟到 ({0}{1}) 且早退 (缺 {2})",
                "⚠️ Irregular: Retraso ({0}{1}) y Salida anticipada (-{2})",
                "⚠️ Anormal : Retard ({0}{1}) & Départ anticipé (-{2})");

            Set("StatusFmt_IrregularLate",
                "⚠️ Düzensiz: Geç Giriş ({0}{1}, {2} Eksik)",
                "⚠️ Irregular: Late In ({0}{1}, {2} Short)",
                "⚠️ Unregelmäßig: Verspätung ({0}{1}, {2} Fehlt)",
                "⚠️ Нарушение: Опоздание ({0}{1}, -{2})",
                "⚠️ غير منتظم: تأخير ({0}{1}، نقص {2})",
                "⚠️ Bêrêkûpêk: Derengmayîn ({0}{1}, {2} Kêm)",
                "⚠️ 异常：迟到 ({0}{1}, 缺勤 {2})",
                "⚠️ Irregular: Entrada tardía ({0}{1}, -{2})",
                "⚠️ Anormal : Retard ({0}{1}, -{2})");

            Set("StatusFmt_IrregularEarly",
                "⚠️ Düzensiz: Erken Çıkış ({0}{1}, {2} Eksik)",
                "⚠️ Irregular: Early Out ({0}{1}, {2} Short)",
                "⚠️ Unregelmäßig: Früh gegangen ({0}{1}, {2} Fehlt)",
                "⚠️ Нарушение: Ранний уход ({0}{1}, -{2})",
                "⚠️ غير منتظم: خروج مبكر ({0}{1}، نقص {2})",
                "⚠️ Bêrêkûpêk: Zû Derketin ({0}{1}, {2} Kêm)",
                "⚠️ 异常：早退 ({0}{1}, 缺勤 {2})",
                "⚠️ Irregular: Salida anticipada ({0}{1}, -{2})",
                "⚠️ Anormal : Départ anticipé ({0}{1}, -{2})");

            Set("StatusFmt_MissingWork",
                "Eksik Çalışma ({0} Eksik)",
                "Incomplete Work ({0} Short)",
                "Fehlzeit ({0} Fehlt)",
                "Недоработка ({0})",
                "عمل ناقص (نقص {0})",
                "Xebata Kêm ({0} Kêm)",
                "工时不足 (缺 {0})",
                "Jornada incompleta (-{0})",
                "Temps insuffisant (-{0})");

            Set("StatusFmt_SinglePunch",
                "⚠️ Düzensiz Basım (Tek Basım / Çıkış Yok, {0} Yok)",
                "⚠️ Irregular Punch (Single Punch / No Out, {0} Missing)",
                "⚠️ Fehlbuchung (Einzelbuchung / Kein Gehen, {0} Fehlt)",
                "⚠️ Сбой отметки (Только вход / Нет выхода, -{0})",
                "⚠️ بصمة ناقصة (دخول فقط / لا يوجد خروج، -{0})",
                "⚠️ Lêdana Çewt (Tenê Ketin / Derketin Tune, {0} Kêm)",
                "⚠️ 漏打卡 (仅打卡一次 / 缺下班卡，缺 {0})",
                "⚠️ Fichaje incompleto (Solo una marca / Sin salida, -{0})",
                "⚠️ Pointage unique (Entrée seule / Pas de sortie, -{0})");

            Set("StatusTag_ExcessBreak",
                " [Mola Aşımı: +{0}{1}]", " [Excess Break: +{0}{1}]", " [Pausenüberschr.: +{0}{1}]",
                " [Перерыв сверх: +{0}{1}]", " [تجاوز الاستراحة: +{0}{1}]", " [Bêhnvedana Zêde: +{0}{1}]",
                " [超时休息: +{0}{1}]", " [Exceso pausa: +{0}{1}]", " [Dépassement pause : +{0}{1}]");

            Set("StatusTag_WeeklyLimit",
                " [Haftalık Limit: Max {0}]", " [Weekly Cap: Max {0}]", " [Wochenlimit: Max {0}]",
                " [Недельный лимит: Макс {0}]", " [الحد الأسبوعي: {0}]", " [Sînorê Heftane: Max {0}]",
                " [周上限: {0}]", " [Límite semanal: Max {0}]", " [Plafond hebdo : Max {0}]");

            Set("StatusTag_MonthlyLimit",
                " [Aylık Limit: Max {0}]", " [Monthly Cap: Max {0}]", " [Monatslimit: Max {0}]",
                " [Месячный лимит: Макс {0}]", " [الحد الشهري: {0}]", " [Sînorê Mehane: Max {0}]",
                " [月上限: {0}]", " [Límite mensual: Max {0}]", " [Plafond mensuel : Max {0}]");

            // 4. Ana Ekran UI, Sayfalama, Menü & Kart Etiketleri
            Set("PageSizeLabel",
                "Sayfa Başına:", "Per Page:", "Pro Seite:", "На стр.:",
                "لكل صفحة:", "Serê rûpelê:", "每页显示：", "Por pág.:", "Par page :");

            Set("PageInfoFormat",
                "Toplam: {0} Kayıt | Sayfa: {1} / {2}",
                "Total: {0} Records | Page: {1} / {2}",
                "Gesamt: {0} Einträge | Seite: {1} / {2}",
                "Всего: {0} записей | Стр.: {1} / {2}",
                "المجموع: {0} سجل | صفحة: {1} / {2}",
                "Giştî: {0} Qeyd | Rûpel: {1} / {2}",
                "共 {0} 条记录 | 第 {1} / {2} 页",
                "Total: {0} registros | Pág: {1} / {2}",
                "Total : {0} entrées | Page : {1} / {2}");

            Set("PageInfoEmpFormat",
                "Toplam: {0} Personel | Sayfa: {1} / {2}",
                "Total: {0} Staff | Page: {1} / {2}",
                "Gesamt: {0} Mitarbeiter | Seite: {1} / {2}",
                "Всего: {0} сотр. | Стр.: {1} / {2}",
                "المجموع: {0} موظف | صفحة: {1} / {2}",
                "Giştî: {0} Karmend | Rûpel: {1} / {2}",
                "共 {0} 名员工 | 第 {1} / {2} 页",
                "Total: {0} empleados | Pág: {1} / {2}",
                "Total : {0} employés | Page : {1} / {2}");

            Set("Tip_FirstPage", "İlk Sayfa", "First Page", "Erste Seite", "Первая страница", "الصفحة الأولى", "Rûpela Yekem", "首页", "Primera página", "Première page");
            Set("Tip_PrevPage", "Önceki Sayfa", "Previous Page", "Vorherige Seite", "Предыдущая страница", "الصفحة السابقة", "Rûpela Berê", "上一页", "Página anterior", "Page précédente");
            Set("Tip_NextPage", "Sonraki Sayfa", "Next Page", "Nächste Seite", "Следующая страница", "الصفحة التالية", "Rûpela Pêş", "下一页", "Página siguiente", "Page suivante");
            Set("Tip_LastPage", "Son Sayfa", "Last Page", "Letzte Seite", "Последняя страница", "الصفحة الأخيرة", "Rûpela Dawî", "末页", "Última página", "Dernière page");
            Set("Tip_ClearDate", "Tarihi Temizle", "Clear Date", "Datum löschen", "Очистить дату", "مسح التاريخ", "Dîrokê Paqij Bike", "清除日期", "Borrar fecha", "Effacer la date");

            Set("Sec_DeviceActions",
                "CİHAZ BAĞLANTISI", "DEVICE TERMINAL", "GERÄTEVERBINDUNG", "ТЕРМИНАЛ",
                "الجهاز والاتصال", "AMÛR Û GIRÊDAN", "设备连接", "TERMINAL", "TERMINAL");

            Set("Sec_Management",
                "YÖNETİM & KURALLAR", "MANAGEMENT", "VERWALTUNG", "УПРАВЛЕНИЕ",
                "الإدارة والقواعد", "RÊVEBERÎ", "管理与规则", "GESTIÓN", "GESTION");

            Set("SyncDeviceTime",
                "Saat Eşitle", "Sync Clock", "Uhr abgleichen", "Синхр. часы",
                "مزامنة الساعة", "Saetê Hevdem Bike", "同步时钟", "Sincr. reloj", "Synchro horloge");

            Set("BtnShiftSchedule",
                "Vardiya Çizelgesi", "Shift Schedule", "Schichtplan", "График смен",
                "جدول الورديات", "Xișteya Nobetê", "排班表", "Horarios", "Planning équipes");

            Set("BtnIrregularPunches",
                "Düzensiz Basımlar", "Irregular Punches", "Fehlbuchungen", "Нарушения",
                "البصمات الناقصة", "Lêdanên Çewt", "异常打卡", "Fichajes irregulares", "Pointages anormaux");

            Set("BtnExportMonthly",
                "Bordro Excel", "Payroll Excel", "Abrechnung Excel", "Табель Excel",
                "تصدير الرواتب Excel", "Bordro Excel", "导出薪资 Excel", "Nómina Excel", "Paie Excel");

            Set("BtnExportDaily",
                "Günlük Excel", "Daily Excel", "Tagesbericht Excel", "Посуточно Excel",
                "تقرير يومي Excel", "Rojane Excel", "导出日报 Excel", "Diario Excel", "Journal Excel");

            Set("BtnRefreshDb",
                "Yenile", "Refresh", "Aktualisieren", "Обновить",
                "تحديث", "Nû Bike", "刷新", "Actualizar", "Actualiser");

            Set("BtnExportAllLogs",
                "Excel'e Aktar", "Export Excel", "Als Excel", "В Excel",
                "تصدير Excel", "Veguhezîne Excel", "导出 Excel", "Exportar Excel", "Exporter Excel");

            Set("BtnExportEmpDetail",
                "Personel Detayı Excel", "Export Staff Excel", "Mitarbeiter Excel", "Карточка Excel",
                "تصدير بطاقة الموظف Excel", "Qerta Karmend Excel", "导出员工明细 Excel", "Ficha empleado Excel", "Fiche salarié Excel");

            Set("BtnRefreshEmpDetail",
                "Yenile", "Refresh", "Aktualisieren", "Обновить",
                "تحديث", "Nû Bike", "刷新", "Actualizar", "Actualiser");

            Set("LblActionType", "İşlem:", "Action:", "Aktion:", "Тип:", "العملية:", "Tevger:", "操作：", "Acción:", "Action :");
            Set("LblVerifyType", "Doğrulama:", "Verify:", "Prüfung:", "Метод:", "التحقق:", "Rêbaz:", "验证：", "Verificación:", "Validation :");

            Set("Card_HeaderIdentity",
                "ÖZLÜK VE KİMLİK BİLGİLERİ", "IDENTITY & PROFILE DETAILS", "STAMMDATEN & PROFIL", "ЛИЧНЫЕ ДАННЫЕ",
                "البيانات الشخصية والوظيفية", "AGAHIYÊN KESANE", "个人档案信息", "DATOS PERSONALES", "IDENTITÉ & PROFIL");

            Set("Card_TcNo", "T.C. Kimlik No:", "National ID:", "Ausweis-Nr.:", "ИИН / Паспорт:", "رقم الهوية:", "Hejmara Nasnameyê:", "身份证号：", "DNI / ID:", "N° Identité :");
            Set("Card_EmpType", "İstihdam Türü:", "Employment Type:", "Beschäftigungsart:", "Тип занятости:", "نوع التوظيف:", "Cureyê Kar:", "雇佣类型：", "Tipo contrato:", "Contrat :");
            Set("Card_Group", "Çalışma Grubu:", "Work Group:", "Abteilung / Gruppe:", "Группа:", "المجموعة:", "Koma Xebatê:", "所属班组：", "Grupo:", "Équipe :");
            Set("Card_Dept", "Departman:", "Department:", "Fachbereich:", "Отдел:", "القسم:", "Beş:", "部门：", "Departamento:", "Département :");
            Set("Card_Title", "Unvan:", "Job Title:", "Position:", "Должность:", "المسمى الوظيفي:", "Sernav:", "职位：", "Cargo:", "Poste :");
            Set("Card_CompanyBranch", "Şirket / Şube:", "Company / Branch:", "Firma / Filiale:", "Компания / Филиал:", "الشركة / الفرع:", "Pargîdanî / Şax:", "公司 / 分部：", "Empresa / Sucursal:", "Société / Site :");
            Set("Card_Rfid", "Kart (RFID) No:", "Card (RFID) No:", "Karten-Nr. (RFID):", "Номер карты (RFID):", "رقم البطاقة:", "Hejmara Qertê:", "卡号 (RFID)：", "Tarjeta (RFID):", "Badge (RFID) :");
            Set("Card_Phone", "Şahsi Telefon:", "Personal Phone:", "Mobiltelefon:", "Личный телефон:", "الهاتف الشخصي:", "Telefona Kesane:", "个人手机：", "Tel. personal:", "Tél. perso :");
            Set("Card_CompanyPhone", "Firma Telefonu:", "Work Phone:", "Diensttelefon:", "Рабочий телефон:", "هاتف العمل:", "Telefona Kar:", "办公电话：", "Tel. empresa:", "Tél. pro :");
            Set("Card_Status", "Durum:", "Status:", "Status:", "Статус:", "الحالة:", "Rewş:", "在职状态：", "Estado:", "Statut :");
            Set("Card_SelectEmployee", "Personel Seçiniz", "Select Employee", "Mitarbeiter wählen", "Выберите сотрудника", "اختر موظفاً", "Karmend Hilbijêre", "请选择员工", "Seleccione empleado", "Choisir un salarié");
            Set("Card_NoEmpFound", "Eşleşen personel yok", "No matching employee", "Kein Treffer", "Не найдено", "لا توجد نتائج", "Karmend nehat dîtin", "未找到匹配员工", "Sin resultados", "Aucun salarié trouvé");
            Set("Card_BadgePrefix", "Sicil / Cihaz ID: {0}", "Badge ID: {0}", "Ausweis-ID: {0}", "Таб. №: {0}", "الرقم الوظيفي: {0}", "ID / Sîcîl: {0}", "工号：{0}", "ID Empleado: {0}", "Matricule : {0}");
            Set("Card_SummaryPeriodFormat", "{0} / {1:D2} DÖNEMİ TOPLAMLARI", "{0} / {1:D2} PERIOD TOTALS", "ZEITRAUM {0} / {1:D2}", "ИТОГИ ЗА {0} / {1:D2}", "إجماليات {0} / {1:D2}", "GIŞTIYA {0} / {1:D2}", "{0} / {1:D2} 汇总统计", "TOTALES {0} / {1:D2}", "TOTAUX {0} / {1:D2}");
            Set("Card_SummaryYearFormat", "{0} (TÜM YIL) TOPLAMLARI", "{0} (FULL YEAR) TOTALS", "GESAMTJAHR {0}", "ИТОГИ ЗА {0} ГОД", "إجماليات عام {0}", "GIŞTIYA SALA {0}", "{0} 全年汇总", "TOTALES AÑO {0}", "TOTAUX ANNÉE {0}");
            Set("Card_WorkedDaysFmt", "{0} Gün", "{0} Days", "{0} Tage", "{0} дн.", "{0} يوم", "{0} Roj", "{0} 天", "{0} Días", "{0} Jours");
            Set("Card_SearchNameHint", "İsimle Ara...", "Search Name...", "Name suchen...", "Поиск ФИО...", "بحث بالاسم...", "Bi nav lêbigere...", "搜索姓名...", "Buscar nombre...", "Nom...");
            Set("Card_SearchTcHint", "T.C. ile Ara...", "Search ID No...", "Ausweis-Nr...", "Поиск ИИН...", "بحث بالهوية...", "Bi nasnameyê...", "搜索证件号...", "Buscar DNI...", "N° ID...");

            Set("TxtStatus_Ready", "Hazır", "Ready", "Bereit", "Готово", "جاهز", "Amade ye", "就绪", "Listo", "Prêt");
            Set("TxtStatus_ReadingLogs", "Loglar Okunuyor...", "Reading Logs...", "Lese Buchungen...", "Чтение логов...", "جاري سحب السجلات...", "Tomar tên xwendin...", "正在读取记录...", "Leyendo registros...", "Lecture des pointages...");
            Set("TxtStatus_LogError", "Log Hatası", "Log Error", "Protokollfehler", "Ошибка логов", "خطأ في السجلات", "Çewtiya Tomaran", "读取出错", "Error de lectura", "Erreur de lecture");
            Set("TxtDeviceTime_Unknown", "Bilinmiyor", "Unknown", "Unbekannt", "Неизвестно", "غير معروف", "Nayê zanîn", "未知", "Desconocido", "Inconnu");
            Set("TxtDeviceTime_OutOfSyncFmt", "Cihaz saati güncel değil! ({0} dk fark)", "Device clock out of sync! ({0} min diff)", "Gerätezeit weicht ab! ({0} Min. Diff.)", "Время устройства не совпадает! ({0} мин)", "ساعة الجهاز غير متطابقة! (فرق {0} د)", "Saeta amûrê ne nû ye! ({0} xulek cudahî)", "设备时钟不同步！(相差 {0} 分钟)", "Reloj desfasado ({0} min)", "Horloge décalée ({0} min)");
            Set("TxtDeviceTime_InSync", "Cihaz saati güncel", "Device clock is in sync", "Gerätezeit ist aktuell", "Часы устройства точны", "ساعة الجهاز مضبوطة", "Saeta amûrê rast e", "设备时钟准确", "Reloj sincronizado", "Horloge à l'heure");

            // Mesaj Kutuları
            Set("Msg_LatestPeriodSynced",
                "Takvim en son hareket verisi olan döneme ({0:yyyy / MMMM}) ayarlandı ve rapor hesaplandı.",
                "Calendar adjusted to the latest recorded period ({0:yyyy / MM}) and report calculated.",
                "Kalender auf letzten Buchungszeitraum ({0:yyyy / MM}) eingestellt und Bericht berechnet.",
                "Календарь настроен на последний период ({0:yyyy / MM}), отчет пересчитан.",
                "تم ضبط التقويم على آخر فترة مسجلة ({0:yyyy / MM}) واحتساب التقرير.",
                "Salname li ser dema herî dawî ({0:yyyy / MM}) hat sazkirin û rapor hat hesibandin.",
                "日历已定位至最近有数据的期间 ({0:yyyy / MM}) 并完成计算。",
                "Calendario ajustado al último período registrado ({0:yyyy / MM}) e informe calculado.",
                "Calendrier aligné sur la dernière période ({0:yyyy / MM}) et rapport recalculé.");

            Set("Msg_InternetTimeSuccess",
                "{0} {1} Canlı Tarih & Saati İnternetten Alındı:\n• Tarih / Saat: {2:dd.MM.yyyy HH:mm:ss} ({3})\n• Takvim {2:yyyy / MM} dönemine odaklandı.{4}",
                "{0} {1} Live Date & Time synced:\n• Date / Time: {2:yyyy-MM-dd HH:mm:ss} ({3})\n• Calendar focused on {2:yyyy / MM}.{4}",
                "{0} {1} Live-Datum & Uhrzeit abgerufen:\n• Datum / Zeit: {2:dd.MM.yyyy HH:mm:ss} ({3})\n• Kalender auf {2:yyyy / MM} gesetzt.{4}",
                "{0} {1} Точное время получено:\n• Дата / Время: {2:dd.MM.yyyy HH:mm:ss} ({3})\n• Период: {2:yyyy / MM}.{4}",
                "تم جلب التوقيت المباشر لـ {0} {1}:\n• التاريخ / الوقت: {2:dd.MM.yyyy HH:mm:ss} ({3})\n• الفترة: {2:yyyy / MM}.{4}",
                "Dîrok û saeta zindî ya {0} {1} hat wergirtin:\n• Dîrok / Saet: {2:dd.MM.yyyy HH:mm:ss} ({3})\n• Salname li ser {2:yyyy / MM} hat fokus kirin.{4}",
                "已同步 {0} {1} 标准网络时间：\n• 日期/时间：{2:yyyy-MM-dd HH:mm:ss} ({3})\n• 报表期间已对齐至 {2:yyyy / MM}。{4}",
                "Hora en vivo de {0} {1} sincronizada:\n• Fecha / Hora: {2:dd/MM/yyyy HH:mm:ss} ({3})\n• Período: {2:yyyy / MM}.{4}",
                "Heure en direct de {0} {1} synchronisée :\n• Date / Heure : {2:dd/MM/yyyy HH:mm:ss} ({3})\n• Période : {2:yyyy / MM}.{4}");

            Set("Msg_InternetTimeFallback",
                "İnternet zaman sunucusuna ulaşılamadı! Bilgisayar sistem saati kullanıldı:\n• Saat: {0:dd.MM.yyyy HH:mm:ss}{1}",
                "Could not reach internet time server! Local system time used:\n• Time: {0:yyyy-MM-dd HH:mm:ss}{1}",
                "Zeitserver nicht erreichbar! Lokale Systemzeit wurde verwendet:\n• Zeit: {0:dd.MM.yyyy HH:mm:ss}{1}",
                "Сервер времени недоступен! Использовано системное время:\n• Время: {0:dd.MM.yyyy HH:mm:ss}{1}",
                "تعذر الوصول لخادم الوقت! تم استخدام ساعة النظام:\n• الوقت: {0:dd.MM.yyyy HH:mm:ss}{1}",
                "Girêdana bi servera demê re çênebû! Saeta komputerê hat bikaranîn:\n• Saet: {0:dd.MM.yyyy HH:mm:ss}{1}",
                "无法连接网络时间服务器，已改用本机系统时间：\n• 时间：{0:yyyy-MM-dd HH:mm:ss}{1}",
                "¡No se pudo conectar al servidor horario! Se usó la hora del sistema:\n• Hora: {0:dd/MM/yyyy HH:mm:ss}{1}",
                "Serveur de temps inaccessible ! Heure du système utilisée :\n• Heure : {0:dd/MM/yyyy HH:mm:ss}{1}");

            Set("Msg_DeviceTimeSyncedAdded",
                "\n• ZKTeco cihaz saati de güncellendi.", "\n• ZKTeco device clock updated.",
                "\n• ZKTeco-Geräteuhr aktualisiert.", "\n• Часы терминала ZKTeco обновлены.",
                "\n• تم تحديث ساعة جهاز ZKTeco أيضاً.", "\n• Saeta amûra ZKTeco jî hat nûkirin.",
                "\n• ZKTeco 考勤机时间也已同步。", "\n• Reloj del terminal ZKTeco actualizado.",
                "\n• L'horloge du terminal ZKTeco a été mise à jour.");

            Set("Msg_DeviceTimeSyncFailedAdded",
                "\n• ZKTeco cihaz saati güncellenemedi.", "\n• Failed to update ZKTeco device clock.",
                "\n• ZKTeco-Geräteuhr konnte nicht aktualisiert werden.", "\n• Не удалось обновить часы терминала.",
                "\n• تعذر تحديث ساعة جهاز ZKTeco.", "\n• Saeta amûra ZKTeco nehat nûkirin.",
                "\n• ZKTeco 设备时钟更新失败。", "\n• No se pudo actualizar el reloj del terminal.",
                "\n• Échec de mise à jour de l'horloge du terminal.");

            Set("Msg_HolidaysFetchedFmt",
                "{0} yılı için {1} {2} resmi tatilleri güncellendi ({3} gün).",
                "Public holidays for {0} ({1} {2}) updated ({3} days).",
                "Feiertage für {0} ({1} {2}) aktualisiert ({3} Tage).",
                "Праздники за {0} год ({1} {2}) обновлены ({3} дн.).",
                "تم تحديث عطلات عام {0} لـ {1} {2} ({3} يوم).",
                "Betlaneyên sala {0} ji bo {1} {2} hatin nûkirin ({3} roj).",
                "已更新 {0} 年 {1} {2} 法定节假日（共 {3} 天）。",
                "Festivos de {0} ({1} {2}) actualizados ({3} días).",
                "Jours fériés {0} ({1} {2}) mis à jour ({3} jours).");

            Set("Msg_DeviceSyncSuccess",
                "Cihaz saati başarıyla güncellendi!\n• Ayarlanan Saat: {0:yyyy-MM-dd HH:mm:ss}",
                "Device clock updated successfully!\n• New Device Time: {0:yyyy-MM-dd HH:mm:ss}",
                "Gerätezeit erfolgreich aktualisiert!\n• Neue Gerätezeit: {0:yyyy-MM-dd HH:mm:ss}",
                "Время устройства успешно обновлено!\n• Новое время: {0:yyyy-MM-dd HH:mm:ss}",
                "تم تحديث ساعة الجهاز بنجاح!\n• الوقت الجديد: {0:yyyy-MM-dd HH:mm:ss}",
                "Saeta amûrê bi serkeftî hat nûkirin!\n• Saeta Nû: {0:yyyy-MM-dd HH:mm:ss}",
                "设备时钟同步成功！\n• 当前设备时间：{0:yyyy-MM-dd HH:mm:ss}",
                "¡Reloj del terminal actualizado!\n• Nueva hora: {0:yyyy-MM-dd HH:mm:ss}",
                "Horloge du terminal mise à jour !\n• Nouvelle heure : {0:yyyy-MM-dd HH:mm:ss}");

            Set("Msg_DeviceSyncNoAck",
                "Cihaza saat komutu gönderildi fakat onay alınamadı. Bağlantıyı kontrol edin.",
                "Clock sync command sent, but terminal did not acknowledge. Check connection.",
                "Zeitsynchronisierung gesendet, aber keine Bestätigung vom Gerät.",
                "Команда отправлена, но терминал не подтвердил обновление времени.",
                "تم إرسال الأمر لكن الجهاز لم يؤكد التحديث. تحقق من الاتصال.",
                "Fermana saetê hat şandin lê bersiv nehat. Girêdanê kontrol bikin.",
                "已发送时间校准指令但未收到设备确认，请检查连接。",
                "Comando enviado pero el terminal no confirmó. Compruebe la conexión.",
                "Commande envoyée sans confirmation du terminal. Vérifiez la connexion.");

            Set("Msg_ReportCalculatedFmt",
                "Vardiya ve mesai raporu hesaplandı: {0} kayıt bulundu.",
                "Attendance and overtime report calculated: {0} records found.",
                "Schicht- & Überstundenbericht berechnet: {0} Einträge gefunden.",
                "Отчет по сменам и переработкам рассчитан: найдено {0} записей.",
                "تم احتساب التقرير بنجاح: تم العثور على {0} سجل.",
                "Rapora nobet û zêdekarîyê hat hesibandin: {0} qeyd hatin dîtin.",
                "考勤与加班报表计算完成：共 {0} 条记录。",
                "Informe calculado correctamente: {0} registros encontrados.",
                "Rapport calculé : {0} lignes trouvées.");

            Set("Msg_ExcelFileLocked",
                "Excel dosyası şu anda açık olduğu için üzerine yazılamadı.\nLütfen dosyayı kapatıp tekrar deneyin.",
                "The Excel file is currently open in another program.\nPlease close the file and try again.",
                "Die Excel-Datei ist derzeit geöffnet.\nBitte schließen Sie die Datei und versuchen Sie es erneut.",
                "Файл Excel сейчас открыт в другой программе.\nЗакройте его и повторите экспорт.",
                "ملف Excel مفتوح حالياً في برنامج آخر.\nيرجى إغلاقه والمحاولة مرة أخرى.",
                "Pelê Excel niha vekirî ye.\nJi kerema xwe pelê bigire û dîsa biceribîne.",
                "Excel 文件当前正被其他程序占用！\n请先关闭该文件后再试。",
                "El archivo Excel está abierto en otro programa.\nCiérrelo e inténtelo de nuevo.",
                "Le fichier Excel est ouvert dans un autre programme.\nFermez-le et réessayez.");

            Set("Msg_CloudBackupSuccess",
                "\n\n☁️ Bulut Yedekleme Başarılı ({0}):\n{1}",
                "\n\n☁️ Cloud Backup Succeeded ({0}):\n{1}",
                "\n\n☁️ Cloud-Backup erfolgreich ({0}):\n{1}",
                "\n\n☁️ Резервная копия в облаке ({0}):\n{1}",
                "\n\n☁️ تم النسخ الاحتياطي السحابي بنجاح ({0}):\n{1}",
                "\n\n☁️ Tomarkirina Ewrî Serkeftî ({0}):\n{1}",
                "\n\n☁️ 云盘备份成功 ({0})：\n{1}",
                "\n\n☁️ Copia en la nube completada ({0}):\n{1}",
                "\n\n☁️ Sauvegarde Cloud réussie ({0}) :\n{1}");

            Set("Msg_CloudBackupFailed",
                "\n\n⚠️ Buluta Kopyalanamadı ({0}):\n{1}",
                "\n\n⚠️ Cloud Copy Failed ({0}):\n{1}",
                "\n\n⚠️ Cloud-Kopie fehlgeschlagen ({0}):\n{1}",
                "\n\n⚠️ Ошибка копирования в облако ({0}):\n{1}",
                "\n\n⚠️ فشل النسخ للسحابة ({0}):\n{1}",
                "\n\n⚠️ Kopîkirina Ewrî Biserneket ({0}):\n{1}",
                "\n\n⚠️ 云盘复制失败 ({0})：\n{1}",
                "\n\n⚠️ Error al copiar a la nube ({0}):\n{1}",
                "\n\n⚠️ Échec de copie Cloud ({0}) :\n{1}");

            // 5. Excel Dışa Aktarma & Yardım Penceresi
            Set("HelpWindowTitle", "Yardım & Bilgi Kılavuzu", "Help & Guide", "Hilfe & Anleitung", "Справка и руководство", "المساعدة والدليل", "Rêber û Alîkarî", "帮助与使用说明", "Ayuda y guía", "Aide & Guide");
            Set("HelpCloseEsc", "Kapat (ESC)", "Close (ESC)", "Schließen (ESC)", "Закрыть (ESC)", "إغلاق (ESC)", "Bigire (ESC)", "关闭 (ESC)", "Cerrar (ESC)", "Fermer (Échap)");

            Set("ExpOpt_Title", "Excel Dışa Aktarma ve Bulut Seçenekleri", "Excel Export & Cloud Options", "Excel-Export & Cloud-Optionen", "Настройки экспорта Excel и облака", "خيارات تصدير Excel والنسخ السحابي", "Vebijarkên Excel û Ewrî", "Excel 导出与云备份选项", "Opciones de exportación Excel y nube", "Options Export Excel & Cloud");
            Set("ExpOpt_Header", "Excel Rapor Formatı & Bulut Aktarımı", "Excel Format & Cloud Backup", "Excel-Format & Cloud-Sicherung", "Формат Excel и облачное копирование", "تنسيق التقرير والنسخ السحابي", "Şêweyê Excel & Kopîya Ewrî", "Excel 报表格式与云备份", "Formato Excel y copia en la nube", "Format Excel & Sauvegarde Cloud");
            Set("ExpOpt_Sub", "Rapor düzenini ve isteğe bağlı bulut depolama hedefini seçiniz.", "Select worksheet layout and optional cloud storage target.", "Wählen Sie das Tabellenlayout und optional einen Cloud-Speicher.", "Выберите структуру листов и облачное хранилище при необходимости.", "اختر تخطيط التقرير ووجهة التخزين السحابي الاختيارية.", "Rêzkirina pelê û cihê hilanîna ewrî hilbijêre.", "请选择导出表格布局以及可选的云盘同步目标。", "Seleccione el formato de tabla y el destino en la nube opcional.", "Choisissez la mise en page et la destination Cloud facultative.");
            Set("ExpOpt_Step1", "1. RAPOR TABLO DÜZENİ:", "1. WORKSHEET LAYOUT:", "1. TABELLEN-LAYOUT:", "1. СТРУКТУРА ТАБЛИЦЫ:", "1. تخطيط الجدول:", "1. RÊZKIRINA TABLOYÊ:", "1. 表格布局方式：", "1. DISEÑO DE TABLA:", "1. DISPOSITION DU TABLEAU :");
            Set("ExpOpt_MultiSheet", "Sekme Sekme (Her Personel İçin Ayrı Excel Sekmesi)", "Multi-Sheet (Separate Tab per Employee)", "Mehrere Blätter (Ein Reiter pro Mitarbeiter)", "Отдельный лист для каждого сотрудника", "أوراق متعددة (صفحة مستقلة لكل موظف)", "Her Karmend Li Rûpeleke Cuda", "分表导出（每位员工独立工作表）", "Varias hojas (Una pestaña por empleado)", "Multi-onglets (Un onglet par salarié)");
            Set("ExpOpt_SingleSheet", "Düz Liste (Tüm Personel Tek Sayfada Alt Alta)", "Single Sheet (All Employees in One Table)", "Einzelblatt (Alle Mitarbeiter in einer Liste)", "Единый список (Все сотрудники на одном листе)", "ورقة واحدة (جميع الموظفين في قائمة واحدة)", "Hemû Karmend Li Yek Rûpelê", "单表导出（所有员工汇总在同一页）", "Hoja única (Todos en una lista)", "Feuille unique (Tous dans un tableau)");
            Set("ExpOpt_Step2", "2. BULUT YEDEKLEME (GOOGLE DRIVE / ONEDRIVE):", "2. CLOUD BACKUP (GOOGLE DRIVE / ONEDRIVE):", "2. CLOUD-SICHERUNG (GOOGLE DRIVE / ONEDRIVE):", "2. ОБЛАЧНОЕ КОПИРОВАНИЕ:", "2. النسخ الاحتياطي السحابي:", "2. HILANÎNA EWRÎ:", "2. 云盘自动备份：", "2. COPIA EN LA NUBE:", "2. SAUVEGARDE CLOUD :");
            Set("ExpOpt_CloudNone", "Yalnızca Bilgisayarıma Kaydet (Buluta Gönderme)", "Save Locally Only (Do Not Copy to Cloud)", "Nur lokal speichern (Keine Cloud)", "Сохранить только локально", "حفظ محلي فقط", "Tenê li komputerê tomar bike", "仅保存到本地电脑", "Guardar solo en el equipo", "Enregistrer en local uniquement");
            Set("ExpOpt_CloudGDrive", "Google Drive'a da Otomatik Kopyala", "Also Copy to Google Drive", "Auch in Google Drive sichern", "Также копировать в Google Drive", "نسخ تلقائي إلى Google Drive أيضاً", "Li Google Drive jî kopî bike", "同时备份至 Google Drive", "Copiar también a Google Drive", "Copier aussi vers Google Drive");
            Set("ExpOpt_CloudOneDrive", "Microsoft OneDrive'a da Otomatik Kopyala", "Also Copy to Microsoft OneDrive", "Auch in Microsoft OneDrive sichern", "Также копировать в OneDrive", "نسخ تلقائي إلى OneDrive أيضاً", "Li Microsoft OneDrive jî kopî bike", "同时备份至 Microsoft OneDrive", "Copiar también a OneDrive", "Copier aussi vers OneDrive");
            Set("ExpOpt_CloudHint", "Seçildiğinde dosya 'ZKTeco_PDKS_Raporlari' klasörüne kopyalanır.", "When selected, file is also copied into the 'ZKTeco_PDKS_Raporlari' folder.", "Bei Auswahl wird die Datei in den Ordner 'ZKTeco_PDKS_Raporlari' kopiert.", "При выборе файл также копируется в папку 'ZKTeco_PDKS_Raporlari'.", "عند التحديد يتم نسخ الملف إلى مجلد 'ZKTeco_PDKS_Raporlari'.", "Dema were hilbijartin pel li peldanka 'ZKTeco_PDKS_Raporlari' tê kopîkirin.", "勾选后将自动同步副本到云盘 'ZKTeco_PDKS_Raporlari' 目录。", "Al elegir nube se copiará a la carpeta 'ZKTeco_PDKS_Raporlari'.", "La copie est placée dans le dossier 'ZKTeco_PDKS_Raporlari'.");
            Set("ExpOpt_BtnExport", "Excel'e Aktar", "Export to Excel", "Exportieren", "Экспортировать", "تصدير إلى Excel", "Veguhezîne Excel", "确认导出", "Exportar", "Exporter");
            Set("ExpOpt_BtnCancel", "İptal", "Cancel", "Abbrechen", "Отмена", "إلغاء", "Betal", "取消", "Cancelar", "Annuler");

            // 6. Personel Özlük Penceresi (EmployeeWindow)
            Set("EmpWin_Title", "Personel ve Özlük Yönetimi", "Employee & Profile Management", "Mitarbeiterverwaltung", "Управление сотрудниками", "إدارة الموظفين والملفات", "Rêveberîya Karmendan", "员工档案管理", "Gestión de empleados", "Gestion du personnel");
            Set("EmpWin_CardTitle", "Personel Özlük Kartı", "Employee Profile Card", "Mitarbeiter-Stammdaten", "Личная карточка сотрудника", "بطاقة بيانات الموظف", "Qerta Kesane ya Karmend", "员工档案卡", "Ficha del empleado", "Fiche du salarié");
            Set("EmpWin_BtnAutoSync", "Loglardan Eksikleri Eşitle", "Sync Missing from Logs", "Fehlende aus Logs laden", "Синхр. из логов", "مزامنة المفقودين من السجل", "Kêmasîyan ji Tomaran Bîne", "从流水补全员工", "Sincronizar desde registros", "Synchro manquants (logs)");
            Set("EmpWin_BtnFetchDevice", "Cihazdan Çek", "Fetch from Device", "Vom Gerät laden", "Загрузить с устройства", "سحب من الجهاز", "Ji Amûrê Bikişîne", "从考勤机读取", "Importar del terminal", "Importer du terminal");
            Set("EmpWin_BtnClear", "Temizle", "Clear", "Leeren", "Очистить", "مسح", "Paqij Bike", "清空", "Limpiar", "Effacer");
            Set("EmpWin_BtnSave", "Kaydet / Güncelle", "Save / Update", "Speichern / Aktualisieren", "Сохранить / Обновить", "حفظ / تحديث", "Tomar / Nû Bike", "保存 / 更新", "Guardar / Actualizar", "Enregistrer");
            Set("EmpWin_BtnDelete", "Seçileni Sil", "Delete Selected", "Auswahl löschen", "Удалить выбранного", "حذف المحدد", "Yê Bijartî Jê Bibe", "删除选中", "Eliminar", "Supprimer");
            Set("EmpWin_ListTitle", "Kayıtlı Personel Listesi", "Registered Staff List", "Mitarbeiterliste", "Список сотрудников", "قائمة الموظفين المسجلين", "Lîsteya Karmendên Tomarkirî", "在册员工列表", "Lista de empleados", "Liste du personnel");

            Set("EmpWin_HintBadge", "Cihaz ID *", "Device ID *", "Geräte-ID *", "ID устройства *", "رقم الجهاز *", "IDya Amûrê *", "设备工号 *", "ID Terminal *", "Matricule *");
            Set("EmpWin_HintName", "Ad Soyad *", "Full Name *", "Vor- und Nachname *", "ФИО *", "الاسم الكامل *", "Nav û Paşnav *", "姓名 *", "Nombre completo *", "Nom et prénom *");
            Set("EmpWin_HintTc", "T.C. Kimlik No", "National ID No", "Ausweis-Nr.", "ИИН / Паспорт", "رقم الهوية", "Hejmara Nasnameyê", "身份证号", "DNI / ID", "N° Identité");
            Set("EmpWin_HintCard", "Kart No (RFID)", "Card No (RFID)", "Karten-Nr. (RFID)", "Карта (RFID)", "رقم البطاقة", "Hejmara Qertê", "卡号 (RFID)", "Tarjeta (RFID)", "N° Badge");
            Set("EmpWin_HintPhone", "Şahsi Telefon", "Personal Phone", "Privattelefon", "Личный телефон", "الهاتف الشخصي", "Telefona Kesane", "个人手机", "Tel. personal", "Tél. perso");
            Set("EmpWin_HintCompPhone", "Firma Telefonu", "Work Phone", "Diensttelefon", "Рабочий телефон", "هاتف العمل", "Telefona Kar", "办公电话", "Tel. empresa", "Tél. pro");
            Set("EmpWin_HintStatus", "Durum", "Status", "Status", "Статус", "الحالة", "Rewş", "状态", "Estado", "Statut");
            Set("EmpWin_HintEmpType", "İstihdam Türü", "Employment Type", "Beschäftigungsart", "Тип занятости", "نوع التوظيف", "Cureyê Kar", "雇佣类型", "Tipo contrato", "Contrat");
            Set("EmpWin_HintCompany", "Şirket", "Company", "Firma", "Компания", "الشركة", "Pargîdanî", "公司", "Empresa", "Société");
            Set("EmpWin_HintBranch", "Şube", "Branch", "Filiale", "Филиал", "الفرع", "Şax", "分部", "Sucursal", "Site");
            Set("EmpWin_HintDept", "Departman", "Department", "Abteilung", "Отдел", "القسم", "Beş", "部门", "Departamento", "Département");
            Set("EmpWin_HintUnit", "Birim", "Unit", "Einheit", "Подразделение", "الوحدة", "Yekîne", "科室/班组", "Unidad", "Unité");
            Set("EmpWin_HintTitle", "Unvan", "Job Title", "Position", "Должность", "المسمى", "Sernav", "职位", "Cargo", "Poste");
            Set("EmpWin_HintGroup", "Grup", "Group", "Gruppe", "Группа", "المجموعة", "Kom", "班组", "Grupo", "Équipe");
            Set("EmpWin_HintShift", "Atanan Vardiya", "Assigned Shift", "Zugewiesene Schicht", "Смена", "الوردية", "Nobet", "默认班次", "Turno asignado", "Horaire affecté");
            Set("EmpWin_HintHireDate", "İşe Giriş", "Hire Date", "Eintritt", "Дата приема", "تاريخ التعيين", "Destpêka Kar", "入职日期", "Fecha alta", "Date d'entrée");
            Set("EmpWin_HintLeaveDate", "İşten Ayrılış", "Leave Date", "Austritt", "Дата увольнения", "تاريخ الترك", "Veqetîna Kar", "离职日期", "Fecha baja", "Date de sortie");
            Set("EmpWin_SearchNameHint", "Ad Soyad / ID...", "Name / ID...", "Name / ID...", "Имя / ID...", "الاسم / الرقم...", "Nav / ID...", "姓名 / 工号...", "Nombre / ID...", "Nom / Matricule...");
            Set("EmpWin_SearchTcHint", "T.C. No...", "ID No...", "Ausweis-Nr...", "ИИН...", "رقم الهوية...", "Nasname...", "身份证号...", "DNI...", "N° ID...");
            Set("EmpWin_AllStatuses", "Tüm Durumlar", "All Statuses", "Alle Status", "Все статусы", "جميع الحالات", "Hemû Rewş", "全部状态", "Todos", "Tous statuts");

            Set("EmpMsg_AutoSyncAdded",
                "Geçiş kayıtlarında bulunup özlük listesinde olmayan {0} personel aktarıldı.",
                "{0} missing employee(s) found in logs have been added to staff profiles.",
                "{0} fehlende(r) Mitarbeiter aus den Protokollen wurden hinzugefügt.",
                "{0} отсутствующих сотрудников из логов добавлены в справочник.",
                "تمت إضافة {0} موظف مفقود من السجلات إلى قائمة الموظفين.",
                "{0} karmendên ku di tomaran de hebûn lê di lîsteyê de tunebûn hatin zêdekirin.",
                "已从考勤流水中自动导入 {0} 名未登记的员工。",
                "Se han añadido {0} empleados faltantes desde los registros.",
                "{0} employé(s) manquant(s) issu(s) des pointages ont été ajoutés.");
            Set("EmpMsg_AutoSyncNone",
                "Geçiş kayıtlarındaki tüm personeller zaten kayıtlı. Eksik yok.",
                "All employees from logs are already registered.",
                "Alle Mitarbeiter aus den Protokollen sind bereits erfasst.",
                "Все сотрудники из логов уже зарегистрированы.",
                "جميع الموظفين في السجلات مسجلون بالفعل.",
                "Hemû karmendên di tomaran de jixwe tomarkirî ne.",
                "流水中的所有员工均已建档，无需补充。",
                "Todos los empleados de los registros ya están registrados.",
                "Tous les salariés des pointages sont déjà enregistrés.");

            // 7. Grup & Statü Yönetimi Penceresi (GroupManagementWindow)
            Set("GrpWin_Title", "Grup ve İstihdam Türü Yönetimi", "Group & Status Management", "Gruppen- & Statusverwaltung", "Группы и типы занятости", "إدارة المجموعات والحالات", "Rêveberîya Kom & Rewşan", "部门分组与雇佣类型管理", "Gestión de grupos y estados", "Gestion des équipes & statuts");
            Set("GrpWin_Header", "Departman, Grup ve İstihdam Türü Yönetimi", "Department, Group & Employment Type Management", "Abteilungs-, Gruppen- & Vertragsverwaltung", "Управление отделами, группами и статусами", "إدارة الأقسام والمجموعات وأنواع التوظيف", "Rêveberîya Beş, Kom û Cureyê Kar", "部门分组与雇佣类型管理中心", "Gestión de departamentos, grupos y contratos", "Gestion des départements, équipes et contrats");
            Set("GrpWin_Sub", "Üretim, Ofis, Kadrolu, Taşeron gibi grupları kolayca ekleyip düzenleyebilirsiniz.", "Easily add and manage work groups (Production, Office) and employment types (Permanent, Subcontractor).", "Verwalten Sie Arbeitsgruppen und Beschäftigungsarten einfach an einem Ort.", "Удобное добавление и управление отделами и типами занятости.", "أضف وأدر مجموعات العمل وأنواع التوظيف بسهولة.", "Komên xebatê û cureyên kar bi hêsanî zêde bikin û birêve bibin.", "轻松添加与管理工作班组（如生产、办公）和雇佣性质（如正式、外包）。", "Añada y gestione fácilmente grupos de trabajo y tipos de contrato.", "Ajoutez et gérez simplement les équipes et types de contrat.");
            Set("GrpWin_LeftTitle", "Çalışma Grupları / Departmanlar", "Work Groups / Departments", "Arbeitsgruppen / Abteilungen", "Рабочие группы / Отделы", "مجموعات العمل / الأقسام", "Komên Xebatê / Beş", "工作班组 / 部门", "Grupos / Departamentos", "Équipes / Départements");
            Set("GrpWin_RightTitle", "İstihdam Türleri / Statüler", "Employment Types / Statuses", "Beschäftigungsarten / Status", "Типы занятости / Статусы", "أنواع التوظيف", "Cureyê Kar / Statu", "雇佣类型 / 用工性质", "Tipos de contrato", "Types de contrat");
            Set("GrpWin_HintGroupName", "Grup Adı (Örn: Üretim, Montaj) *", "Group Name (e.g. Production) *", "Gruppenname (z.B. Produktion) *", "Название группы *", "اسم المجموعة *", "Navê Komê *", "分组名称 *", "Nombre del grupo *", "Nom de l'équipe *");
            Set("GrpWin_HintTypeName", "Statü Adı (Örn: Taşeron, Kadrolu) *", "Type Name (e.g. Subcontractor) *", "Bezeichnung (z.B. Subunternehmer) *", "Тип занятости *", "نوع التوظيف *", "Navê Statuyê *", "类型名称 *", "Nombre del tipo *", "Nom du statut *");
            Set("GrpWin_HintDesc", "Açıklama (Opsiyonel)", "Description (Optional)", "Beschreibung (Optional)", "Описание (необязательно)", "الوصف (اختياري)", "Ravekirin (Vebijarkî)", "备注说明（可选）", "Descripción (Opcional)", "Description (Facultatif)");
            Set("GrpWin_BtnAddGroup", "+ Yeni Grup Ekle", "+ Add Group", "+ Gruppe hinzufügen", "+ Добавить группу", "+ إضافة مجموعة", "+ Koma Nû Zêde Bike", "+ 添加分组", "+ Añadir grupo", "+ Ajouter équipe");
            Set("GrpWin_BtnDelGroup", "Seçili Grubu Sil", "Delete Group", "Gruppe löschen", "Удалить группу", "حذف المجموعة", "Komê Jê Bibe", "删除分组", "Eliminar grupo", "Supprimer équipe");
            Set("GrpWin_BtnAddType", "+ Yeni Tür Ekle", "+ Add Type", "+ Art hinzufügen", "+ Добавить тип", "+ إضافة نوع", "+ Cureyê Nû Zêde Bike", "+ 添加类型", "+ Añadir tipo", "+ Ajouter contrat");
            Set("GrpWin_BtnDelType", "Seçili Türü Sil", "Delete Type", "Art löschen", "Удалить тип", "حذف النوع", "Cureyê Jê Bibe", "删除类型", "Eliminar tipo", "Supprimer contrat");
            Set("GrpCol_GroupName", "Grup Adı", "Group Name", "Gruppenname", "Группа", "اسم المجموعة", "Navê Komê", "分组名称", "Grupo", "Équipe");
            Set("GrpCol_TypeName", "İstihdam Türü", "Employment Type", "Beschäftigungsart", "Тип занятости", "نوع التوظيف", "Cureyê Kar", "雇佣类型", "Tipo", "Contrat");
            Set("GrpCol_Desc", "Açıklama", "Description", "Beschreibung", "Описание", "الوصف", "Ravekirin", "说明", "Descripción", "Description");

            // 8. Vardiya & Mesai Kuralları Penceresi (ShiftWindow)
            Set("ShfWin_Title", "Vardiya ve Fazla Mesai Kuralları", "Shift & Overtime Rules", "Schicht- & Überstundenregeln", "Правила смен и переработок", "قواعد الورديات والعمل الإضافي", "Rêzikên Nobet û Zêdekarîyê", "班次与加班规则设置", "Reglas de turnos y horas extras", "Règles d'horaires & heures supp.");
            Set("ShfWin_PresetTitle", "Hızlı Vardiya Şablonları", "Quick Shift Templates", "Schnellvorlagen", "Быстрые шаблоны", "قوالب سريعة", "Şablonên Bilez", "快捷班次模板", "Plantillas rápidas", "Modèles rapides");
            Set("ShfWin_PresetSub", "Tek tıkla hazır saatleri doldurup düzenleyebilirsiniz:", "Fill standard shift hours with one click and customize:", "Standardzeiten mit einem Klick laden und anpassen:", "Заполните расписание в один клик:", "املأ ساعات العمل بنقرة واحدة ثم عدلها:", "Bi yek klîkê demjimêrên amade dagirin:", "一键填充常见班次参数并可随时微调：", "Rellene horarios con un clic y personalícelos:", "Remplissez un modèle en un clic et ajustez :");
            Set("ShfWin_PresetDay", "☀️ Gündüz (08:30 - 18:00)", "☀️ Day (08:30 - 18:00)", "☀️ Tag (08:30 - 18:00)", "☀️ Дневная (08:30 - 18:00)", "☀️ نهاري (08:30 - 18:00)", "☀️ Roj (08:30 - 18:00)", "☀️ 白班 (08:30 - 18:00)", "☀️ Diurno (08:30 - 18:00)", "☀️ Jour (08:30 - 18:00)");
            Set("ShfWin_PresetNight", "🌙 Gece (22:00 - 06:00)", "🌙 Night (22:00 - 06:00)", "🌙 Nacht (22:00 - 06:00)", "🌙 Ночная (22:00 - 06:00)", "🌙 ليلي (22:00 - 06:00)", "🌙 Şev (22:00 - 06:00)", "🌙 夜班 (22:00 - 06:00)", "🌙 Nocturno (22:00 - 06:00)", "🌙 Nuit (22:00 - 06:00)");
            Set("ShfWin_PresetPartTime", "⏱️ Yarı Zamanlı (13:00 - 18:00)", "⏱️ Part-Time (13:00 - 18:00)", "⏱️ Teilzeit (13:00 - 18:00)", "⏱️ Неполная (13:00 - 18:00)", "⏱️ دوام جزئي (13:00 - 18:00)", "⏱️ Nîv-dem (13:00 - 18:00)", "⏱️ 兼职班 (13:00 - 18:00)", "⏱️ Parcial (13:00 - 18:00)", "⏱️ Temps partiel (13:00 - 18:00)");
            Set("ShfWin_PresetEarly", "🌅 Erken (07:00 - 15:30)", "🌅 Early (07:00 - 15:30)", "🌅 Früh (07:00 - 15:30)", "🌅 Ранняя (07:00 - 15:30)", "🌅 مبكر (07:00 - 15:30)", "🌅 Zû (07:00 - 15:30)", "🌅 早班 (07:00 - 15:30)", "🌅 Mañana (07:00 - 15:30)", "🌅 Matin (07:00 - 15:30)");
            Set("ShfWin_DetailTitle", "Vardiya Saatleri ve Mesai Kuralları", "Shift Hours & Overtime Configuration", "Schichtdetails & Arbeitsregeln", "Параметры смены и правила учета", "تفاصيل الوردية وقواعد العمل", "Hûrguliyên Nobet û Rêzikên Kar", "班次详情与工时计算规则", "Detalles del turno y reglas", "Détails d'horaire et règles");
            Set("ShfWin_HintName", "Vardiya Adı *", "Shift Name *", "Schichtname *", "Название смены *", "اسم الوردية *", "Navê Nobetê *", "班次名称 *", "Nombre del turno *", "Nom de l'horaire *");
            Set("ShfWin_LblIn", "Giriş:", "In:", "Beginn:", "Вход:", "دخول:", "Ketin:", "上班：", "Entrada:", "Entrée :");
            Set("ShfWin_LblOut", "Çıkış:", "Out:", "Ende:", "Выход:", "خروج:", "Derketin:", "下班：", "Salida:", "Sortie :");
            Set("ShfWin_LblReqWork", "Zorunlu(s):", "Req(h):", "Soll(Std):", "Норма(ч):", "المطلوب(س):", "Pêwîst(sa):", "应出勤(h)：", "Jornada(h):", "Durée(h) :");
            Set("ShfWin_LblLunch", "Mola(dk):", "Break(m):", "Pause(m):", "Перерыв(м):", "استراحة(د):", "Bêhn(dk):", "休息(分)：", "Pausa(m):", "Pause(m) :");
            Set("ShfWin_ChkOvernight", "Gece Vardiyası (Ertesi güne sarkan)", "Overnight Shift (Crosses midnight)", "Nachtschicht (Über Mitternacht)", "Ночная (переход через полночь)", "وردية ليلية (تتجاوز منتصف الليل)", "Nobeta Şevê (Derbasî roja din dibe)", "跨天夜班（过零点）", "Turno nocturno (cruza medianoche)", "Équipe de nuit (passe minuit)");
            Set("ShfWin_LblGrace", "Tolerans(dk):", "Grace(m):", "Toleranz(m):", "Допуск(м):", "تسامح(د):", "Lêborîn(dk):", "宽限(分)：", "Margen(m):", "Tolérance(m) :");
            Set("ShfWin_LblMinOt", "Mesai Eşiği(dk):", "OT Min(m):", "Schwelle(m):", "Порог(м):", "أدنى إضافي(د):", "Sînor(dk):", "加班起算(分)：", "Mín. extra(m):", "Seuil HS(m) :");
            Set("ShfWin_LblDailyMax", "Gün Max(s):", "Day Max(h):", "Tag Max(h):", "День Макс(ч):", "يومي أقصى(س):", "Roj Max(sa):", "日上限(h)：", "Máx. día(h):", "Max jour(h) :");
            Set("ShfWin_LblWeeklyMax", "Hafta Max(s):", "Week Max(h):", "Woche Max(h):", "Нед. Макс(ч):", "أسبوعي(س):", "Hefte Max(sa):", "周上限(h)：", "Máx. sem(h):", "Max sem.(h) :");
            Set("ShfWin_LblMonthlyMax", "Ay Max(s):", "Month Max(h):", "Monat Max(h):", "Мес. Макс(ч):", "شهري(س):", "Meh Max(sa):", "月上限(h)：", "Máx. mes(h):", "Max mois(h) :");
            Set("ShfWin_LblDupSec", "Mükerrer(sn):", "Dup. Filter(s):", "Sperrzeit(s):", "Антидубль(с):", "التكرار(ث):", "Dûbare(sn):", "防重间隔(秒)：", "Filtro dup.(s):", "Anti-doublon(s) :");
            Set("ShfWin_LblTargetGrp", "Hedef Grup:", "Target Group:", "Zielgruppe:", "Группа:", "المجموعة:", "Koma Armanc:", "适用组别：", "Grupo:", "Équipe :");
            Set("ShfWin_WinGroupTitle", "Sabah & Akşam Mesai Kuralları", "Morning & Evening Overtime Window", "Überstunden-Zeitfenster", "Правила утренних и вечерних переработок", "نوافذ العمل الإضافي", "Rêzikên Zêdekarîya Sibeh û Êvarê", "早晚加班时段与限制规则", "Ventana de horas extras", "Plages d'heures supplémentaires");
            Set("ShfWin_ChkEarlyOt", "Sabah Erken Gelme Mesaiye Sayılsın", "Count Early Arrival as Overtime", "Frühes Kommen als Überstunden zählen", "Учитывать ранний приход", "احتساب الحضور المبكر كإضافي", "Zû hatin wek zêdekarî were hesibandin", "提前上班计入加班", "Contar entrada temprana", "Compter arrivée anticipée");
            Set("ShfWin_LblMorningMax", "Sabah Max(s):", "Morning Max(h):", "Früh Max(h):", "Утро Макс(ч):", "أقصى صباحي(س):", "Sibeh Max(sa):", "早班上限(h)：", "Máx. mañana(h):", "Max matin(h) :");
            Set("ShfWin_LblOtStart", "Akşam Mesai Başl.:", "Evening OT Start:", "Überstunden ab:", "Перераб. с:", "بدء الإضافي:", "Destpêka Êvarê:", "加班开始：", "Inicio extra:", "Début HS :");
            Set("ShfWin_LblOtEnd", "Bitiş:", "End:", "Ende:", "До:", "نهاية:", "Dawî:", "结束：", "Fin:", "Fin :");
            Set("ShfWin_ChkExcludeNight", "Gece 24:00 Sonrası Mesailer Silinsin", "Exclude Post-Midnight (24:00+) OT", "Überstunden nach 24:00 streichen", "Не считать после 24:00", "استبعاد الإضافي بعد منتصف الليل", "Zêdekarîya piştî nîvê şevê nehesibîne", "剔除零点后加班时段", "Excluir horas tras medianoche", "Exclure HS après minuit");
            Set("ShfWin_ChkDisableLimits", "⚡ Limit Yok (Tüm Fazla Mesai Sayılsın)", "⚡ No Limits (Approve All Overtime)", "⚡ Ohne Limit (Alle Überstunden)", "⚡ Без ограничений (Всё в переработку)", "⚡ بلا حدود (اعتماد الكل)", "⚡ Bê Sînor (Hemû Zêdekarî)", "⚡ 不设上限（全部加班计入核算）", "⚡ Sin límites (Aprobar todas las extras)", "⚡ Sans plafond (Tout valider)");
            Set("ShfWin_ChkApplyAll", "Gruptaki / Statüdeki Tüm Personele Uygula", "Auto-Apply to Group / Status Employees", "Automatisch auf Zielgruppe anwenden", "Автоприменение ко всей группе", "تطبيق تلقائي على كل المجموعة", "Li hemû karmendên komê bicîh bîne", "自动应用于同组/同类型员工", "Aplicar al grupo automáticamente", "Appliquer automatiquement à l'équipe");
            Set("ShfWin_LblWkdMult", "H.İçi:", "Wkday:", "Werktag:", "Будни:", "عادي:", "Roja Kar:", "平日：", "Lab.:", "Sem. :");
            Set("ShfWin_LblWknMult", "H.Sonu:", "Wknd:", "Wochenende:", "Вых.:", "نهاية أسبوع:", "Dawiya Hefte:", "周末：", "Fin sem.:", "Week-end :");
            Set("ShfWin_LblHolMult", "Tatil:", "Holiday:", "Feiertag:", "Праздник:", "عطلة:", "Betlane:", "节假：", "Festivo:", "Férié :");
            Set("ShfWin_LblRounding", "Yuvarlama:", "Rounding:", "Rundung:", "Округление:", "التقريب:", "Dorveger:", "取整：", "Redondeo:", "Arrondi :");
            Set("ShfWin_Round0", "Yuvarlama Yok (0 dk)", "None (0 min)", "Keine (0 Min.)", "Нет (0 мин)", "بدون تقريب", "Tune (0 dk)", "不取整 (0 分)", "Sin redondeo", "Aucun (0 min)");
            Set("ShfWin_Round15", "15 Dakika", "15 Minutes", "15 Minuten", "15 минут", "15 دقيقة", "15 Xulek", "15 分钟", "15 Minutos", "15 Minutes");
            Set("ShfWin_Round30", "30 Dakika", "30 Minutes", "30 Minuten", "30 минут", "30 دقيقة", "30 Xulek", "30 分钟", "30 Minutos", "30 Minutes");
            Set("ShfWin_Round60", "60 Dakika", "60 Minutes", "60 Minuten", "60 минут", "60 دقيقة", "60 Xulek", "60 分钟", "60 Minutos", "60 Minutes");
            Set("ShfWin_RetroTitle", "Kayıt Davranışı:", "Update Mode:", "Änderungsmodus:", "Режим сохранения:", "وضع الحفظ:", "Rêbaza Tomarê:", "更新应用范围：", "Modo de guardado:", "Mode de mise à jour :");
            Set("ShfWin_RbRetro", "Geçmişi de Güncelle (Tüm dönemlere uygula)", "Update Past & Future Records", "Vergangenheit & Zukunft aktualisieren", "Применить ко всем периодам", "تحديث الماضي والمستقبل", "Raborî û Pêşerojê Nû Bike", "追溯并更新所有历史记录", "Actualizar pasado y futuro", "Mettre à jour passé et futur");
            Set("ShfWin_RbKeepPast", "Eski Veriler Korunsun (Yeni kural olarak ekle)", "Keep Past Intact (Create New Version)", "Alte Daten behalten (Neue Regel)", "Сохранить прошлое (Как новое правило)", "حفظ القديم (إنشاء قاعدة جديدة)", "Daneyên Kevin Biparêze", "保留历史数据（存为新规则）", "Mantener historial (Crear nueva)", "Conserver le passé (Créer nouvelle)");
            Set("ShfWin_ListTitle", "Kayıtlı Vardiya Planları", "Registered Shift Rules", "Gespeicherte Schichtpläne", "Список смен и правил", "قواعد الورديات المحفوظة", "Planên Nobetê yên Tomarkirî", "已保存的班次规则列表", "Reglas de turno guardadas", "Règles d'horaires enregistrées");

            Set("ShfCol_Name", "Vardiya Adı", "Shift Name", "Schichtname", "Название", "اسم الوردية", "Navê Nobetê", "班次名称", "Turno", "Horaire");
            Set("ShfCol_In", "Giriş", "Start", "Beginn", "Начало", "بدء", "Ketin", "上班", "Inicio", "Début");
            Set("ShfCol_Out", "Çıkış", "End", "Ende", "Конец", "انتهاء", "Derketin", "下班", "Fin", "Fin");
            Set("ShfCol_Req", "Zorunlu(s)", "Req(h)", "Soll(h)", "Норма(ч)", "المطلوب", "Pêwîst", "工时", "Jornada", "Durée");
            Set("ShfCol_Grp", "Hedef Grup", "Group", "Gruppe", "Группа", "المجموعة", "Kom", "适用组", "Grupo", "Équipe");
            Set("ShfCol_MaxOt", "Max Mesai", "Max OT", "Max ÜS", "Макс Перер.", "أقصى إضافي", "Max Zêde.", "日上限", "Máx Extra", "Max HS");
            Set("ShfCol_Wkd", "H.İçi x", "Wkday x", "Werk. x", "Буд. x", "عادي x", "Kar x", "平日倍率", "Lab. x", "Sem. x");
            Set("ShfCol_Wkn", "H.Sonu x", "Wknd x", "WE x", "Вых. x", "عطلة أ. x", "Dawiya H. x", "周末倍率", "FS x", "WE x");
            Set("ShfCol_EarlyChk", "Erken Mesai", "Early OT", "Früh ÜS", "Ранняя", "مبكر", "Zû", "早班加班", "Extra mañ.", "HS Matin");
            Set("ShfCol_MorningMax", "Sabah Max", "Morn Max", "Früh Max", "Утро Макс", "صباح أقصى", "Sibeh Max", "早上限", "Mañ. Máx", "Matin Max");
            Set("ShfCol_OtEnd", "Mesai Bitiş", "OT End", "ÜS Ende", "Конец перер.", "نهاية إضافي", "Dawî Zêde.", "加班截止", "Fin Extra", "Fin HS");
            Set("ShfCol_NoLimit", "Limitsiz", "No Limit", "Kein Limit", "Без лимита", "بلا حد", "Bê Sînor", "无上限", "Sin límite", "Illimité");
            Set("ShfCol_Thresh", "Eşik(dk)", "Thresh(m)", "Schwelle", "Порог", "العتبة", "Sînor", "阈值", "Umbral", "Seuil");
            Set("ShfCol_Grace", "Tolerans", "Grace", "Toleranz", "Допуск", "تسامح", "Lêborîn", "宽限", "Margen", "Tolérance");
            Set("ShfCol_Lunch", "Mola(dk)", "Break(m)", "Pause(m)", "Перерыв", "استراحة", "Bêhn", "休息", "Pausa", "Pause");
            Set("ShfCol_Night", "Gece", "Night", "Nacht", "Ночь", "ليلي", "Şev", "夜班", "Noche", "Nuit");

            Set("ShfMsg_SelectToDelete",
                "Lütfen silmek istediğiniz vardiyayı listeden seçiniz.", "Please select a shift from the list to delete.",
                "Bitte wählen Sie eine Schicht zum Löschen aus.", "Выберите смену из списка для удаления.",
                "يرجى تحديد وردية من القائمة للحذف.", "Ji kerema xwe ji lîsteyê nobetekê hilbijêrin.",
                "请先在列表中选择要删除的班次。", "Seleccione un turno de la lista para eliminar.", "Veuillez sélectionner un horaire à supprimer.");
            Set("ShfMsg_CreatedNew",
                "Eski dönem kayıtları korundu ve yeni kural olarak eklendi.", "Previous history was kept intact and the new shift rule was created.",
                "Alte Daten wurden beibehalten und eine neue Regel wurde erstellt.", "Прошлые данные сохранены, добавлено новое правило.",
                "تم الحفاظ على السجلات السابقة وإنشاء القاعدة الجديدة.", "Tomarên kevin hatin parastin û rêzika nû hat çêkirin.",
                "已保留历史计算规则并创建为新规则版本。", "Historial anterior conservado y nueva regla creada.", "Historique conservé et nouvelle règle créée.");
            Set("ShfMsg_UpdatedAll",
                "Vardiya kuralı kaydedildi ve puantaja yansıtıldı.", "Shift rule saved and applied to calculations.",
                "Schichtregel gespeichert und auf Berechnungen angewendet.", "Правило смены сохранено и применено.",
                "تم حفظ قاعدة الوردية وتطبيقها على الحسابات.", "Rêzika nobetê hat tomarkirin û li hesabê hat zêdekirin.",
                "班次规则已保存并更新计算。", "Regla de turno guardada y aplicada.", "Règle d'horaire enregistrée et appliquée.");

            // 9. Vardiya Çizelgesi Penceresi (ShiftScheduleWindow)
            Set("SchWin_Title", "Haftalık / Tarih Bazlı Vardiya Çizelgesi", "Shift Schedule Management", "Schichtplan-Verwaltung", "График смен по датам", "جدول الورديات حسب التاريخ", "Xișteya Nobetê ya li gorî Dîrokê", "按日期排班计划", "Programación de turnos", "Planning des horaires");
            Set("SchWin_Header", "Tarih Bazlı Vardiya Çizelgesi", "Date-Based Shift Schedule", "Datumsbasierter Schichtplan", "График смен по датам", "جدول الورديات الزمني", "Bernameya Nobetê ya Dîrokî", "员工阶段排班计划", "Calendario de turnos", "Calendrier des rotations");
            Set("SchWin_Sub", "Örn: Personel 1. hafta gündüz, 2. hafta gece vardiyasındaysa tarih aralığı atayarak otomatik hesaplatabilirsiniz.", "Assign alternating shifts for specific date ranges (e.g., Week 1 Day, Week 2 Night).", "Weisen Sie Mitarbeitern wechselnde Schichten für bestimmte Zeiträume zu.", "Назначайте смены сотрудникам на определенные недели или диапазоны дат.", "خصص ورديات مختلفة للموظفين حسب نطاقات التواريخ.", "Ji bo serdemên cuda nobetên taybet li karmendan bar bikin.", "为员工指定特定日期范围的轮班规则（如第1周白班、第2周夜班）。", "Asigne turnos rotativos a los empleados según rangos de fechas.", "Affectez des rotations d'horaires sur des plages de dates précises.");
            Set("SchWin_FormTitle", "Yeni Vardiya Dönemi Ata", "Assign Shift Period", "Schichtzeitraum zuweisen", "Назначить период смены", "تعيين فترة وردية", "Serdema Nobetê Bide", "分配排班周期", "Asignar período de turno", "Affecter une période");
            Set("SchWin_LblEmp", "Personel:", "Employee:", "Mitarbeiter:", "Сотрудник:", "الموظف:", "Karmend:", "员工：", "Empleado:", "Salarié :");
            Set("SchWin_LblShift", "Vardiya:", "Shift:", "Schicht:", "Смена:", "الوردية:", "Nobet:", "班次：", "Turno:", "Horaire :");
            Set("SchWin_LblStart", "Başlangıç:", "Start:", "Start:", "Начало:", "البداية:", "Destpêk:", "开始日期：", "Inicio:", "Début :");
            Set("SchWin_LblEnd", "Bitiş:", "End (Opt.):", "Ende (Opt.):", "Конец (необ.):", "النهاية:", "Dawî:", "结束(可选)：", "Fin (Opc.):", "Fin (Opt.) :");
            Set("SchWin_HintDesc", "Açıklama / Not", "Description / Note", "Notiz / Beschreibung", "Примечание", "ملاحظة", "Têbinî", "备注说明", "Nota / Descripción", "Note / Commentaire");
            Set("SchWin_ListTitle", "Atanan Vardiya Çizelgeleri", "Assigned Shift Schedules", "Zugewiesene Schichtpläne", "Назначенные графики", "الجداول المسجلة", "Xișteyên Tomarkirî", "已分配排班列表", "Horarios asignados", "Plannings enregistrés");
            Set("SchCol_EmpId", "ID", "ID", "ID", "ID", "الرقم", "ID", "工号", "ID", "Matricule");
            Set("SchCol_EmpName", "Ad Soyad", "Name", "Name", "ФИО", "الاسم", "Nav", "姓名", "Nombre", "Nom");
            Set("SchCol_Shift", "Vardiya Kuralı", "Shift Rule", "Schichtregel", "Правило смены", "قاعدة الوردية", "Nobet", "班次", "Turno", "Horaire");
            Set("SchCol_Start", "Başlangıç", "Start Date", "Startdatum", "Дата начала", "تاريخ البدء", "Destpêk", "开始日期", "Inicio", "Date début");
            Set("SchCol_End", "Bitiş", "End Date", "Enddatum", "Дата оконч.", "تاريخ الانتهاء", "Dawî", "结束日期", "Fin", "Date fin");
            Set("SchCol_Desc", "Açıklama", "Note", "Notiz", "Примечание", "ملاحظة", "Têbinî", "说明", "Nota", "Note");
            Set("SchMsg_SelectShift", "Lütfen uygulanacak vardiyayı seçiniz.", "Please select a shift to assign.", "Bitte wählen Sie eine Schicht aus.", "Выберите смену.", "يرجى اختيار الوردية.", "Ji kerema xwe nobetekê hilbijêre.", "请选择要分配的班次。", "Seleccione un turno.", "Veuillez sélectionner un horaire.");
            Set("SchMsg_SelectStart", "Lütfen başlangıç tarihini seçiniz.", "Please select a start date.", "Bitte Startdatum wählen.", "Выберите дату начала.", "يرجى تحديد تاريخ البدء.", "Ji kerema xwe roja destpêkê hilbijêre.", "请选择开始日期。", "Seleccione una fecha de inicio.", "Veuillez choisir une date de début.");

            // 10. Düzensiz Basımlar Penceresi (IrregularPunchesWindow)
            Set("IrrWin_Title", "Düzensiz Basım Takip Paneli", "Irregular Punches Tracker", "Fehlbuchungen-Überwachung", "Контроль нарушений отметок", "مركز متابعة البصمات الناقصة", "Navenda Şopandina Lêdanên Çewt", "异常打卡监测面板", "Control de fichajes irregulares", "Suivi des pointages anormaux");
            Set("IrrWin_Header", "Parmak İzi & Kart Düzensizlik Merkezi", "Irregular Punch Detection Center", "Fehlbuchungen & Anomalien", "Анализ сбоев и нарушений отметок", "مركز كشف الحركات غير المنتظمة", "Navenda Tesbîta Lêdanên Bêrêkûpêk", "异常与漏打卡检测中心", "Detección de fichajes anómalos", "Détection des pointages anormaux");
            Set("IrrWin_Sub", "Tek basıp çıkış basmayanlar, geç kalanlar ve erken çıkanlar burada listelenir.", "Single punches (missing check-out), late arrivals, and early departures are listed here.", "Hier werden fehlende Ausgangsbuchungen, Verspätungen und frühes Gehen angezeigt.", "Здесь отображаются пропуски выхода, опоздания и ранние уходы.", "تظهر هنا البصمات الفردية بدون خروج وحالات التأخير والمغادرة المبكرة.", "Karmendên ku derketin lê nedane, dereng mane an zû derketine li vir têne nîşandan.", "汇总显示漏打下班卡、迟到及早退的异常考勤记录。", "Listado de fichajes únicos sin salida, retrasos y salidas anticipadas.", "Liste les oublis de sortie, retards et départs anticipés.");
            Set("IrrWin_BtnExport", "Excel'e Aktar", "Export to Excel", "Als Excel", "В Excel", "تصدير إلى Excel", "Veguhezîne Excel", "导出 Excel", "Exportar Excel", "Exporter Excel");
            Set("IrrWin_KpiTotal", "TOPLAM DÜZENSİZ", "TOTAL IRREGULAR", "GESAMT ANOMALIEN", "ВСЕГО НАРУШЕНИЙ", "إجمالي المخالفات", "GIŞTÎ BÊRÊKÛPÊK", "异常记录总计", "TOTAL IRREGULARES", "TOTAL ANOMALIES");
            Set("IrrWin_KpiMissing", "TEK BASIM (ÇIKIŞ YOK)", "MISSING CHECK-OUT", "OHNE GEHEN-BUCHUNG", "НЕТ ВЫХОДА", "بدون خروج", "BÊ DERKETIN", "漏打下班卡", "SIN SALIDA", "SANS SORTIE");
            Set("IrrWin_KpiLateEarly", "GEÇ GİRİŞ & ERKEN ÇIKIŞ", "LATE & EARLY OUT", "SPÄT & FRÜH GEHEN", "ОПОЗДАНИЯ И УХОДЫ", "تأخير وخروج مبكر", "DERENG & ZÛ", "迟到与早退", "RETRASOS Y SALIDAS", "RETARDS & DÉPARTS");
            Set("IrrWin_HintSearchName", "Ad Soyad / ID...", "Name / ID...", "Name / ID...", "ФИО / ID...", "الاسم / الرقم...", "Nav / ID...", "姓名 / 工号...", "Nombre / ID...", "Nom / Matricule...");
            Set("IrrWin_HintSearchTc", "T.C. No...", "ID No...", "Ausweis-Nr...", "ИИН...", "رقم الهوية...", "Nasname...", "身份证号...", "DNI...", "N° ID...");
            Set("IrrWin_LblType", "Tür:", "Type:", "Art:", "Тип:", "النوع:", "Cure:", "类型：", "Tipo:", "Type :");
            Set("IrrWin_TypeAll", "Tümü", "All Irregularities", "Alle Anomalien", "Все нарушения", "الكل", "Hemû", "全部异常", "Todas", "Toutes");
            Set("IrrWin_TypeMissing", "Tek Basım (Çıkış Yok)", "Single Punch (No Out)", "Kein Ausgang", "Нет выхода", "دخول فقط", "Çûn Tune", "漏下班卡", "Sin salida", "Sans sortie");
            Set("IrrWin_TypeLate", "Geç Kalanlar", "Late Arrivals", "Verspätungen", "Опоздавшие", "المتأخرون", "Derengmayîn", "迟到", "Retrasos", "Retards");
            Set("IrrWin_TypeEarly", "Erken Çıkanlar", "Early Departures", "Früh gegangen", "Ранний уход", "خروج مبكر", "Zû Derketin", "早退", "Salidas ant.", "Départs ant.");
            Set("IrrWin_TypeIncomplete", "Eksik Çalışmalar", "Incomplete Hours", "Fehlzeiten", "Недоработка", "عمل ناقص", "Xebata Kêm", "工时不足", "Incompletas", "Incomplets");
            Set("IrrWin_BtnClear", "Temizle", "Clear", "Zurücksetzen", "Сбросить", "مسح", "Paqij Bike", "重置", "Limpiar", "Réinitialiser");
            Set("IrrWin_CountFmt", "{0} Kayıt", "{0} Records", "{0} Einträge", "{0} зап.", "{0} سجل", "{0} Qeyd", "{0} 条", "{0} Reg.", "{0} Lignes");
            Set("IrrWin_KpiPersonFmt", "{0} Kişi", "{0} Staff", "{0} Pers.", "{0} чел.", "{0} موظف", "{0} Kes", "{0} 人", "{0} Pers.", "{0} Pers.");
            Set("IrrCol_Reason", "⚠️ Düzensizlik Nedeni", "⚠️ Reason / Alert", "⚠️ Grund / Hinweis", "⚠️ Причина", "⚠️ سبب المخالفة", "⚠️ Sedema Çewtîyê", "⚠️ 异常原因", "⚠️ Motivo", "⚠️ Motif d'alerte");
            Set("Irr_NoData", "Dışa aktarılacak düzensiz kayıt bulunmuyor.", "No irregular records to export.", "Keine Fehlbuchungen zum Exportieren vorhanden.", "Нет записей для экспорта.", "لا توجد سجلات للتصدير.", "Qeyda çewt ji bo veguheztinê tune.", "没有可导出的异常记录。", "No hay registros para exportar.", "Aucune anomalie à exporter.");

            // 11. DeviceSyncConfigWindow Mesajları
            Set("DevSync_MsgNotConnected",
                "Cihaz bağlı değil. Lütfen ana ekrandan cihaza bağlanın.", "Device not connected. Connect from the main screen first.",
                "Gerät nicht verbunden. Bitte zuerst am Hauptfenster verbinden.", "Устройство не подключено. Подключитесь на главном экране.",
                "الجهاز غير متصل. يرجى الاتصال من الشاشة الرئيسية أولاً.", "Amûr ne girêdayî ye. Ji kerema xwe pêşî girêbidin.",
                "设备未连接，请先在主界面连接考勤机。", "Terminal no conectado. Conéctese primero.", "Terminal non connecté. Connectez-le d'abord.");

            Set("DevSync_MsgCalendarSuccess",
                "Takvim odaklandı: {0} {1}\n• Saat: {2:yyyy-MM-dd HH:mm:ss}",
                "Calendar synchronized: {0} {1}\n• Local Time: {2:yyyy-MM-dd HH:mm:ss}",
                "Kalender synchronisiert: {0} {1}\n• Ortszeit: {2:dd.MM.yyyy HH:mm:ss}",
                "Календарь синхронизирован: {0} {1}\n• Время: {2:dd.MM.yyyy HH:mm:ss}",
                "تمت مزامنة التقويم: {0} {1}\n• التوقيت: {2:yyyy-MM-dd HH:mm:ss}",
                "Salname hat hevdemkirin: {0} {1}\n• Saet: {2:yyyy-MM-dd HH:mm:ss}",
                "日历已对齐至：{0} {1}\n• 当地时间：{2:yyyy-MM-dd HH:mm:ss}",
                "Calendario sincronizado: {0} {1}\n• Hora: {2:dd/MM/yyyy HH:mm:ss}",
                "Calendrier aligné : {0} {1}\n• Heure locale : {2:dd/MM/yyyy HH:mm:ss}");

            Set("DevSync_SrcInternet", "Canlı İnternet Saati", "Live Internet Time", "Live-Internetzeit", "Интернет-время", "التوقيت عبر الإنترنت", "Dema Zindî ya Înternetê", "标准网络时间", "Hora de internet", "Heure Internet");
            Set("DevSync_SrcLocal", "Yerel Saat Dönüşümü", "Local Time Conversion", "Lokale Zeitzonen-Umrechnung", "Локальное преобразование", "تحويل الوقت المحلي", "Saeta Xwecihî", "本地时区换算", "Conversión local", "Conversion locale");
            Set("DevSync_MsgClockSuccess",
                "Cihaz saati başarıyla güncellendi!\n• Ülke: {0} {1}\n• Saat Dilimi: {2}\n• Yeni Saat: {3:yyyy-MM-dd HH:mm:ss}\n• Kaynak: {4}",
                "Device clock updated!\n• Country: {0} {1}\n• Timezone: {2}\n• New Time: {3:yyyy-MM-dd HH:mm:ss}\n• Source: {4}",
                "Gerätezeit aktualisiert!\n• Land: {0} {1}\n• Zeitzone: {2}\n• Neue Zeit: {3:dd.MM.yyyy HH:mm:ss}\n• Quelle: {4}",
                "Время устройства обновлено!\n• Страна: {0} {1}\n• Пояс: {2}\n• Время: {3:dd.MM.yyyy HH:mm:ss}\n• Источник: {4}",
                "تم تحديث ساعة الجهاز!\n• البلد: {0} {1}\n• المنطقة الزمنية: {2}\n• الوقت الجديد: {3:yyyy-MM-dd HH:mm:ss}\n• المصدر: {4}",
                "Saeta amûrê hat nûkirin!\n• Welat: {0} {1}\n• Herêma Saetê: {2}\n• Saeta Nû: {3:yyyy-MM-dd HH:mm:ss}\n• Çavkanî: {4}",
                "设备时钟已更新！\n• 国家：{0} {1}\n• 时区：{2}\n• 设备新时间：{3:yyyy-MM-dd HH:mm:ss}\n• 来源：{4}",
                "¡Reloj actualizado!\n• País: {0} {1}\n• Zona horaria: {2}\n• Nueva hora: {3:dd/MM/yyyy HH:mm:ss}\n• Fuente: {4}",
                "Horloge mise à jour !\n• Pays : {0} {1}\n• Fuseau : {2}\n• Nouvelle heure : {3:dd/MM/yyyy HH:mm:ss}\n• Source : {4}");
            Set("DevSync_MsgClockFailed",
                "Cihaza saat gönderilirken hata oluştu. Bağlantıyı kontrol edin.", "Failed to update device clock. Check terminal connection.",
                "Fehler beim Senden der Zeit ans Gerät. Verbindung prüfen.", "Не удалось отправить время на устройство.",
                "فشل إرسال الوقت إلى الجهاز. تحقق من الاتصال.", "Şandina saetê bo amûrê biserneket.",
                "发送时间到考勤机失败，请检查设备连接。", "Error al enviar la hora al terminal.", "Erreur d'envoi de l'heure au terminal.");
            Set("DevSync_MsgHolidaySuccess",
                "{0} {1} ({2}) yılına ait {3} adet resmi tatil puantaja işlendi.",
                "{3} public holidays for {0} {1} ({2}) synced to payroll.",
                "{3} Feiertage für {0} {1} ({2}) wurden aktualisiert.",
                "Загружено {3} праздников для {0} {1} ({2}).",
                "تم تحديث {3} عطلة رسمية لـ {0} {1} ({2}).",
                "{3} betlaneyên fermî ji bo {0} {1} ({2}) hatin tomarkirin.",
                "已为 {0} {1} ({2}) 同步 {3} 天法定节假日。",
                "{3} días festivos de {0} {1} ({2}) sincronizados.",
                "{3} jours fériés pour {0} {1} ({2}) synchronisés.");
            Set("Msg_DeviceSyncFallback",
                "İnternet bağlantısı yok! Cihaz bilgisayarınızın saatine göre güncellendi:\n• Saat: {0:yyyy-MM-dd HH:mm:ss}",
                "No internet connection! Device synced to PC local time:\n• Time: {0:yyyy-MM-dd HH:mm:ss}",
                "Keine Internetverbindung! Gerät auf lokale PC-Zeit gesetzt:\n• Zeit: {0:dd.MM.yyyy HH:mm:ss}",
                "Нет интернета! Установлено локальное время ПК:\n• Время: {0:dd.MM.yyyy HH:mm:ss}",
                "لا يوجد اتصال بالإنترنت! تم ضبط الجهاز حسب ساعة الكمبيوتر:\n• الوقت: {0:yyyy-MM-dd HH:mm:ss}",
                "Înternet tune! Amûr li gorî saeta komputerê hat sazkirin:\n• Saet: {0:yyyy-MM-dd HH:mm:ss}",
                "无网络连接！已将设备同步为本机电脑时间：\n• 时间：{0:yyyy-MM-dd HH:mm:ss}",
                "¡Sin internet! Terminal ajustado a la hora del PC:\n• Hora: {0:dd/MM/yyyy HH:mm:ss}",
                "Pas d'Internet ! Terminal réglé sur l'heure du PC :\n• Heure : {0:dd/MM/yyyy HH:mm:ss}");
            Set("Msg_GenericError", "Hata: {0}", "Error: {0}", "Fehler: {0}", "Ошибка: {0}", "خطأ: {0}", "Çewtî: {0}", "错误：{0}", "Error: {0}", "Erreur : {0}");

            // 12. Excel Export Başlıkları
            Set("Excel_TitleEmpCard", "PERSONEL DETAYLI GÜNLÜK ÇALIŞMA VE MESAİ KARTI", "EMPLOYEE DAILY ATTENDANCE & OVERTIME SHEET", "MITARBEITER-TAGESBERICHT & ÜBERSTUNDEN", "ТАБЕЛЬ РАБОЧЕГО ВРЕМЕНИ СОТРУДНИКА", "بطاقة الدوام اليومي والعمل الإضافي للموظف", "QERTA XEBAT Û ZÊDEKARÎYA ROJANE YA KARMEND", "员工每日考勤与加班明细表", "FICHA DIARIA DE ASISTENCIA Y HORAS EXTRAS", "FICHE QUOTIDIENNE DE PRÉSENCE ET HEURES SUPP.");
            Set("Excel_RowTotal", "TOPLAM", "TOTAL", "GESAMT", "ИТОГО", "المجموع", "GIŞTÎ", "合计", "TOTAL", "TOTAL");
            Set("Excel_SheetMonthly", "Mesai ve Gece Ayrımı", "Attendance & Overtime", "Zeiterfassung", "Табель и смены", "الحضور والإضافي", "Puantaj & Şev", "考勤与加班", "Asistencia y extras", "Présence & Heures supp.");
            Set("Excel_SheetDaily", "Günlük Puantaj", "Daily Timesheet", "Tagesbericht", "Посуточный табель", "التقرير اليومي", "Puantaja Rojane", "每日明细", "Registro diario", "Relevé quotidien");
            Set("Excel_SheetLogs", "Geçiş Kayıtları", "Punch Logs", "Buchungsprotokolle", "Логи проходов", "سجلات البصمة", "Tomarên Ketinê", "打卡流水", "Fichajes brutos", "Pointages bruts");
            Set("Excel_ColUnit", "Birim", "Unit", "Einheit", "Подразд.", "الوحدة", "Yekîne", "班组", "Unidad", "Unité");
            Set("Excel_ColCompanyBranch", "Şirket / Şube", "Company / Branch", "Firma / Filiale", "Компания / Филиал", "الشركة / الفرع", "Pargîdanî / Şax", "公司 / 分部", "Empresa / Sucursal", "Société / Site");
            Set("Excel_ColCardNo", "Kart (RFID)", "Card (RFID)", "Karten-Nr.", "Карта", "البطاقة", "Qert", "卡号", "Tarjeta", "Badge");

            // ShiftScheduleWindow Eksik Yardım Anahtarları
            Set("SchHelpTitle_Main",
                "Tarih Bazlı Vardiya Çizelgesi", "Date-Based Shift Schedule", "Datumsbasierter Schichtplan", "График смен по датам",
                "جدول الورديات حسب التاريخ", "Xișteya Nobetê", "按日期排班说明", "Programación de turnos", "Planning des horaires");
            Set("SchHelpDesc_Main",
                "Personellerin belirli tarihlerde hangi vardiyada çalışacağını tanımlayın. Atanan aralıkta otomatik olarak o vardiya kuralı uygulanır.",
                "Define which shift rule applies to an employee during a specific date range. Assigned schedules override the employee's default shift.",
                "Legen Sie fest, welche Schichtregel in einem Zeitraum gilt. Geplante Schichten überschreiben die Standardschicht.",
                "Укажите правило смены для выбранных дат. График имеет приоритет над стандартной сменой сотрудника.",
                "حدد الوردية المطبقة للموظف خلال فترة زمنية محددة. الأولوية للجدول الزمني.",
                "Diyar bike ka di kîjan dîrokan de kîjan nobet dê li karmendî were bikaranîn.",
                "为员工设置特定时间段应用的班次规则。排班记录优先于员工档案中的默认班次。",
                "Defina qué turno se aplica en un rango de fechas. Tiene prioridad sobre el turno por defecto.",
                "Définissez l'horaire applicable sur une plage de dates. Ce planning prévaut sur l'horaire par défaut.");

            // GroupManagementWindow Yardım Anahtarları
            Set("GrpHelpTitle_Groups",
                "Çalışma Grupları / Departmanlar", "Work Groups / Departments", "Arbeitsgruppen / Abteilungen", "Рабочие группы",
                "مجموعات العمل والأقسام", "Komên Xebatê / Beş", "工作组与部门说明", "Grupos y departamentos", "Équipes & Départements");
            Set("GrpHelpDesc_Groups",
                "Şirketinizdeki bölümleri (Üretim, Muhasebe, Saha vb.) burada tanımlayıp puantajda ayrı ayrı filtreleyebilirsiniz.",
                "Manage your departments or work teams here so you can filter attendance and overtime reports by team.",
                "Verwalten Sie Abteilungen und Teams, um Berichte gezielt zu filtern.",
                "Создавайте отделы и группы для удобной фильтрации в отчетах.",
                "أدر أقسام الشركة وفرق العمل لتصفية التقارير بسهولة.",
                "Beşên kompaniya xwe li vir saz bike da ku di raporan de bi hêsanî parzûn bikî.",
                "在此管理公司部门或工作组，以便在考勤报表中按组筛选统计。",
                "Gestione aquí departamentos y grupos para filtrar los informes.",
                "Gérez ici vos services et équipes pour filtrer les rapports.");

            Set("GrpHelpTitle_Types",
                "İstihdam Türleri / Statüler", "Employment Types", "Beschäftigungsarten", "Типы занятости",
                "أنواع التوظيف", "Cureyên Kar", "用工类型说明", "Tipos de contrato", "Types de contrat");
            Set("GrpHelpDesc_Types",
                "Kadrolu, Taşeron, Stajyer gibi çalışma statülerini tanımlayın; mesai kurallarını statüye göre özelleştirin.",
                "Define employee contract categories such as Permanent, Subcontractor, or Intern.",
                "Definieren Sie Vertragsarten wie Festangestellt, Subunternehmer oder Praktikant.",
                "Определяйте статусы занятости (штатный, подрядчик, стажер) для разных правил переработок.",
                "حدد تصنيفات التوظيف مثل الدائم والمقاول والمتدرب.",
                "Cureyên kar mîna Kadro, Taşeron, Stajyer diyar bike.",
                "定义正式工、外包、实习生等雇佣类别，用于分类统计与规则匹配。",
                "Defina categorías contractuales como Fijo, Subcontratado o Becario.",
                "Définissez les catégories de contrat : CDI, Sous-traitant, Stagiaire.");

            // Bulut Servis Mesajları
            Set("Cloud_SourceNotFound", "Kaynak Excel dosyası bulunamadı: {0}", "Source file not found: {0}", "Quelldatei nicht gefunden: {0}", "Исходный файл не найден: {0}", "الملف غير موجود: {0}", "Pel nehat dîtin: {0}", "未找到源文件：{0}", "Archivo de origen no encontrado: {0}", "Fichier source introuvable : {0}");
            Set("Cloud_InvalidType", "Geçersiz bulut depolama türü.", "Invalid cloud storage type.", "Ungültiger Cloud-Speichertyp.", "Неверный тип облака.", "نوع التخزين السحابي غير صالح.", "Cureyê ewrî nederbasdar e.", "无效的云存储类型。", "Tipo de almacenamiento en la nube no válido.", "Type de stockage Cloud invalide.");
            Set("Cloud_NotFoundOneDrive", "Bilgisayarınızda Microsoft OneDrive klasörü bulunamadı.", "Microsoft OneDrive folder was not detected on this PC.", "Microsoft OneDrive-Ordner wurde nicht gefunden.", "Папка Microsoft OneDrive не найдена на этом ПК.", "لم يتم العثور على مجلد OneDrive.", "Peldanka OneDrive nehat dîtin.", "未在此电脑检测到 Microsoft OneDrive 文件夹。", "No se encontró la carpeta de OneDrive.", "Dossier Microsoft OneDrive introuvable.");
            Set("Cloud_NotFoundGoogleDrive", "Bilgisayarınızda Google Drive masaüstü klasörü bulunamadı.", "Google Drive desktop folder was not detected on this PC.", "Google Drive-Ordner wurde nicht gefunden.", "Папка Google Drive не найдена на этом ПК.", "لم يتم العثور على مجلد Google Drive.", "Peldanka Google Drive nehat dîtin.", "未在此电脑检测到 Google Drive 文件夹。", "No se encontró la carpeta de Google Drive.", "Dossier Google Drive introuvable.");

            // EmployeeWindow & ShiftWindow & IrregularPunchesWindow Yardım Anahtarları
            RegisterEmployeeAndShiftAndIrregularHelpKeys();
        }

        private static void RegisterEmployeeAndShiftAndIrregularHelpKeys()
        {
            // EmployeeWindow 26 ? Yardım anahtarları (öz ve son kullanıcı dostu)
            Set("EmpHelp_Badge_T", "Personel ID / Sicil No", "Badge / Device ID", "Ausweis- / Geräte-ID", "Табельный ID", "رقم الجهاز / الموظف", "IDya Amûrê", "考勤工号 / ID", "ID de terminal", "Matricule / ID");
            Set("EmpHelp_Badge_D", "Cihazdaki parmak izi / yüz tanıma numarasıyla birebir aynı olmalıdır.", "Must exactly match the user ID registered on the ZKTeco terminal.", "Muss exakt mit der Benutzer-ID im ZKTeco-Gerät übereinstimmen.", "Должен точно совпадать с ID пользователя в терминале ZKTeco.", "يجب أن يطابق رقم المستخدم المسجل في جهاز البصمة.", "Divê bi IDya di amûrê ZKTeco de yek be.", "必须与 ZKTeco 考勤机中的登记工号完全一致。", "Debe coincidir exactamente con el ID registrado en el terminal.", "Doit correspondre exactement à l'ID du terminal ZKTeco.");

            Set("EmpHelp_Name_T", "Ad ve Soyad", "Full Name", "Vor- und Nachname", "ФИО сотрудника", "الاسم الكامل", "Nav û Paşnav", "姓名", "Nombre y apellidos", "Nom et prénom");
            Set("EmpHelp_Name_D", "Personelin raporlarda ve bordrolarda görünecek tam adı ve soyadıdır.", "Full name shown across attendance reports and Excel payroll sheets.", "Vollständiger Name für Berichte und Excel-Abrechnungen.", "Полное имя для отчетов и табелей Excel.", "الاسم الكامل الظاهر في التقارير وجداول Excel.", "Navê temam ku di rapor û tabloyan de tê nîşandan.", "用于报表及导出 Excel 表格中显示的员工姓名。", "Nombre completo mostrado en informes y hojas Excel.", "Nom complet affiché dans les rapports et exports Excel.");

            Set("EmpHelp_TcNo_T", "T.C. / Kimlik No", "National ID No", "Ausweis- / Steuer-Nr.", "ИИН / Паспорт", "رقم الهوية", "Hejmara Nasnameyê", "身份证 / 证件号", "DNI / Identificación", "N° Identité");
            Set("EmpHelp_TcNo_D", "Bordro ve arama filtrelerinde kullanılan kimlik numarasıdır.", "National ID or SSN used for payroll and instant search filters.", "Ausweis- oder Sozialversicherungsnummer für Suche und Abrechnung.", "Номер документа для поиска и кадрового учета.", "رقم الهوية الوطنية المستخدم في البحث وكشوف الرواتب.", "Hejmara nasnameyê ya ji bo lêgerîn û bordroyê.", "用于搜索筛选及薪资归档的身份证号。", "Número de documento utilizado en búsquedas y nóminas.", "Numéro d'identité utilisé pour les recherches et la paie.");

            Set("EmpHelp_Card_T", "Kart No / RFID", "Card / RFID No", "RFID-Kartennummer", "Номер карты RFID", "رقم البطاقة RFID", "Hejmara Qerta RFID", "卡号 (RFID)", "Número de tarjeta RFID", "N° de badge RFID");
            Set("EmpHelp_Card_D", "Personelin cihaza okuttuğu proximity / RFID kart numarasıdır.", "Proximity / RFID card number used on the attendance terminal.", "Nummer der RFID-Stempelkarte am Terminal.", "Номер бесконтактной карты RFID сотрудника.", "رقم بطاقة الدخول المستخدمة على الجهاز.", "Hejmara qerta ku karmend li amûrê dide xwendin.", "员工在考勤机上刷卡使用的感应卡号。", "Número de tarjeta RFID asignada al empleado.", "Numéro de badge RFID utilisé sur la pointeuse.");

            Set("EmpHelp_Phone_T", "Şahsi Telefon", "Personal Phone", "Privattelefon", "Личный телефон", "الهاتف الشخصي", "Telefona Kesane", "个人电话", "Teléfono personal", "Téléphone personnel");
            Set("EmpHelp_Phone_D", "Personelin kişisel cep telefonu numarasıdır.", "Employee's personal mobile phone number.", "Private Mobilnummer des Mitarbeiters.", "Личный мобильный телефон сотрудника.", "رقم الهاتف الشخصي للموظف.", "Hejmara telefona destan a kesane.", "员工个人手机号码。", "Teléfono móvil personal del empleado.", "Numéro de téléphone portable personnel.");

            Set("EmpHelp_CompanyPhone_T", "Firma / Dahili Telefon", "Company / Ext. Phone", "Diensttelefon", "Рабочий телефон", "هاتف الشركة / التحويلة", "Telefona Kar / Navxweyî", "公司 / 分机电话", "Teléfono de empresa", "Téléphone professionnel");
            Set("EmpHelp_CompanyPhone_D", "Şirket içi dahili numara veya kurumsal telefon hattıdır.", "Office extension or corporate phone line.", "Interne Durchwahl oder geschäftliche Rufnummer.", "Внутренний или корпоративный номер телефона.", "الرقم الداخلي أو خط العمل المؤسسي.", "Hejmara navxweyî an xeta kompanyayê.", "公司办公电话或内部分机号码。", "Extensión interna o línea corporativa.", "Ligne professionnelle ou numéro interne.");

            Set("EmpHelp_Status_T", "Çalışma Durumu", "Employment Status", "Arbeitsstatus", "Статус работы", "حالة العمل", "Rewşa Xebatê", "在职状态", "Estado laboral", "Statut d'activité");
            Set("EmpHelp_Status_D", "Personelin aktif çalışıp çalışmadığını (Aktif / Pasif / İzinli) belirler.", "Defines whether the staff member is Active, Inactive (Left), or On Leave.", "Legt fest, ob der Mitarbeiter aktiv, ausgeschieden oder im Urlaub ist.", "Определяет статус сотрудника: работает, уволен или в отпуске.", "يحدد ما إذا كان الموظف نشطاً أو غادر العمل أو في إجازة.", "Diyar dike ka karmend çalak, neçalak an destûrî ye.", "设置员工当前状态（在职 / 离职 / 请假）。", "Indica si el empleado está Activo, Inactivo o De permiso.", "Définit si le salarié est Actif, Inactif ou En congé.");

            Set("EmpHelp_EmploymentType_T", "İstihdam Türü", "Employment Type", "Beschäftigungsart", "Тип занятости", "نوع التوظيف", "Cureyê Kar", "雇佣类型", "Tipo de contrato", "Type de contrat");
            Set("EmpHelp_EmploymentType_D", "Kadrolu, Taşeron, Sözleşmeli, Stajyer gibi çalışma statüsüdür.", "Contract type such as Permanent, Subcontractor, Contract, or Intern.", "Vertragsart wie Festangestellt, Subunternehmer oder Praktikant.", "Категория занятости: штат, подрядчик, договор, стажер.", "تصنيف التوظيف مثل مثبت، مقاول، بعقد، متدرب.", "Cureyê peymana kar mîna Kadro, Taşeron, Stajyer.", "员工用工性质，如正式工、外包、合同工或实习生。", "Categoría contractual como Fijo, Subcontratado o Becario.", "Catégorie de contrat : CDI, Sous-traitant, Stagiaire.");

            Set("EmpHelp_Company_T", "Şirket / Firma", "Company", "Firma / Unternehmen", "Компания", "الشركة", "Pargîdanî", "所属公司", "Empresa", "Société");
            Set("EmpHelp_Company_D", "Personelin bağlı olduğu şirket unvanıdır.", "Legal entity or company name.", "Name des Unternehmens.", "Название организации.", "اسم الشركة التابع لها الموظف.", "Navê kompanya ku karmend pê ve girêdayî ye.", "员工所属的公司名称。", "Nombre de la empresa.", "Raison sociale de l'entreprise.");

            Set("EmpHelp_Branch_T", "Şube / Lokasyon", "Branch / Location", "Filiale / Standort", "Филиал", "الفرع / الموقع", "Şax / Cih", "分公司 / 地点", "Sucursal / Sede", "Site / Établissement");
            Set("EmpHelp_Branch_D", "Personelin görev yaptığı şube veya tesis adıdır.", "Branch or facility where the employee works.", "Niederlassung oder Werk des Mitarbeiters.", "Филиал или объект работы сотрудника.", "الفرع أو الموقع الذي يعمل به الموظف.", "Şax an cihê xebatê yê karmendî.", "员工工作的分公司或厂区名称。", "Sede o centro de trabajo.", "Établissement ou site d'affectation.");

            Set("EmpHelp_Department_T", "Departman", "Department", "Abteilung", "Отдел", "القسم", "Beş", "部门", "Departamento", "Département");
            Set("EmpHelp_Department_D", "Personelin görev yaptığı departmandır (Örn: Muhasebe, Üretim).", "Department such as Accounting, Production, IT.", "Fachabteilung wie Buchhaltung, Produktion, IT.", "Отдел сотрудника (Бухгалтерия, Производство и т.д.).", "القسم الإداري للموظف.", "Beşa ku karmend lê dixebite.", "员工所属的职能部门（如财务部、生产部）。", "Departamento al que pertenece.", "Service ou département d'appartenance.");

            Set("EmpHelp_Unit_T", "Alt Birim / Servis", "Sub-Unit / Team", "Untereinheit / Team", "Участок / Бюро", "الوحدة الفرعية", "Yekîneya Binxet", "下属班组 / 科室", "Subunidad / Sección", "Unité / Service");
            Set("EmpHelp_Unit_D", "Departman içindeki alt birim veya ekip bilgisidir.", "Specific team or sub-unit under the department.", "Spezifisches Team innerhalb der Abteilung.", "Конкретная бригада или участок внутри отдела.", "الوحدة الفرعية ضمن القسم.", "Yekîneya taybet di nav beşê de.", "部门下设的具体小组或科室。", "Equipo específico dentro del departamento.", "Équipe spécifique au sein du service.");

            Set("EmpHelp_Title_T", "Görev / Unvan", "Job Title", "Position / Titel", "Должность", "المسمى الوظيفي", "Sernav / Peywir", "职务 / 职称", "Puesto / Cargo", "Fonction / Poste");
            Set("EmpHelp_Title_D", "Personelin kurumdaki resmi görevi veya unvanıdır.", "Official job title (Engineer, Specialist, Operator).", "Offizielle Berufsbezeichnung (Ingenieur, Fachkraft, etc.).", "Официальная должность сотрудника.", "المسمى الوظيفي الرسمي للموظف.", "Peywira fermî ya karmendî.", "员工在公司的正式职位或头衔。", "Cargo o puesto oficial.", "Intitulé officiel du poste.");

            Set("EmpHelp_Group_T", "Personel Grubu", "Work Group", "Mitarbeitergruppe", "Рабочая группа", "مجموعة العمل", "Koma Karmendan", "工作班组", "Grupo de trabajo", "Équipe");
            Set("EmpHelp_Group_D", "Vardiya kuralları ve filtreleme için personelin çalışma grubudur.", "Work group used for shift rule assignment and report filtering.", "Gruppe für Schichtregeln und Berichtsfilter.", "Группа для привязки правил смен и фильтрации.", "مجموعة العمل المستخدمة لتطبيق الورديات والتصفية.", "Koma xebatê ya ji bo nobet û parzûnkirinê.", "用于排班规则匹配和报表分组筛选的工作组。", "Grupo asignado para reglas y filtros.", "Équipe utilisée pour les règles et le filtrage.");

            Set("EmpHelp_Shift_T", "Varsayılan Vardiya", "Default Shift", "Standardschicht", "Смена по умолчанию", "الوردية الافتراضية", "Nobeta Bingehîn", "默认班次", "Turno por defecto", "Horaire par défaut");
            Set("EmpHelp_Shift_D", "Personelin puantajında uygulanacak varsayılan vardiya planıdır.", "Default shift rule used to calculate this employee's attendance.", "Standardschicht für die Arbeitszeitberechnung dieses Mitarbeiters.", "Правило смены по умолчанию для расчета табеля.", "الوردية الافتراضية المعتمدة لحساب دوام هذا الموظف.", "Planê nobeta bingehîn a vî karmendî.", "计算该员工日常出勤及加班时使用的默认班次规则。", "Turno predeterminado para el cálculo de asistencia.", "Horaire par défaut pour le calcul de présence.");

            Set("EmpHelp_HireDate_T", "İşe Giriş Tarihi", "Hire Date", "Eintrittsdatum", "Дата приема", "تاريخ التعيين", "Dîroka Destpêkê", "入职日期", "Fecha de ingreso", "Date d'embauche");
            Set("EmpHelp_HireDate_D", "Personelin işe başladığı resmi tarihtir.", "Official employment start date.", "Offizielles Einstellungsdatum.", "Дата приема сотрудника на работу.", "تاريخ بدء العمل الرسمي.", "Dîroka fermî ya destpêkirina kar.", "员工正式入职日期。", "Fecha oficial de inicio.", "Date officielle d'embauche.");

            Set("EmpHelp_LeaveDate_T", "İşten Ayrılış Tarihi", "Leave Date", "Austrittsdatum", "Дата увольнения", "تاريخ انتهاء الخدمة", "Dîroka Veqetînê", "离职日期", "Fecha de baja", "Date de sortie");
            Set("EmpHelp_LeaveDate_D", "Personelin işten ayrıldığı tarihtir (Çalışanlar için boş bırakılır).", "Official termination/leave date (leave empty for active staff).", "Austrittsdatum (bei aktiven Mitarbeitern leer lassen).", "Дата увольнения (для работающих оставьте пустым).", "تاريخ ترك العمل (يترك فارغاً للنشطين).", "Dîroka veqetînê (ji bo yên dixebitin vala bihêle).", "员工离职日期（在职员工请留空）。", "Fecha de salida (dejar vacío si sigue activo).", "Date de départ (laisser vide si actif).");

            Set("EmpHelp_AutoSyncLogs_T", "Loglardan Eksikleri Eşitle", "Sync Missing from Logs", "Fehlende aus Logs laden", "Синхронизация из логов", "مزامنة المفقودين", "Kêmasîyan ji Tomaran Bîne", "从流水同步缺漏员工", "Sincronizar desde registros", "Synchro depuis les logs");
            Set("EmpHelp_AutoSyncLogs_D", "Geçiş loglarında basımı bulunan ancak listede olmayan tüm personelleri otomatik ekler.", "Detects user IDs existing in attendance logs that lack a profile and adds them automatically.", "Erkennt Buchungs-IDs ohne Personalakte und legt diese automatisch an.", "Находит ID из логов без карточки и автоматически создает профили.", "يكتشف الموظفين الموجودين في السجلات دون ملف ويضيفهم تلقائياً.", "Karmendên ku di tomaran de hene lê di lîsteyê de tunin bixweber zêde dike.", "自动识别考勤流水中存在但尚未建立员工档案的工号并补全建档。", "Detecta empleados presentes en fichajes sin ficha y los crea automáticamente.", "Détecte les matricules présents dans les pointages sans fiche et les crée.");

            Set("EmpHelp_FetchDevice_T", "Cihazdan Kullanıcı Çek", "Fetch Users from Device", "Benutzer vom Gerät laden", "Загрузка с терминала", "سحب الموظفين من الجهاز", "Karmendan ji Amûrê Bîne", "从设备读取员工", "Importar usuarios del terminal", "Importer depuis le terminal");
            Set("EmpHelp_FetchDevice_D", "Bağlı ZKTeco cihazındaki tüm kayıtlı isim ve kart bilgilerini doğrudan veritabanına aktarır.", "Imports all registered user names and RFID card numbers directly from the connected device.", "Importiert alle Namen und Kartennummern direkt vom verbundenen ZKTeco-Gerät.", "Импортирует имена и номера карт непосредственно с терминала ZKTeco.", "يسحب الأسماء وأرقام البطاقات مباشرة من جهاز البصمة المتصل.", "Hemû nav û qertên di amûra ZKTeco de rasterast tîne nav bernameyê.", "直接从已连接的 ZKTeco 设备读取所有已登记用户的姓名和卡号。", "Importa nombres y tarjetas directamente desde el terminal conectado.", "Importe les noms et badges directement depuis le terminal connecté.");

            Set("EmpHelp_ClearForm_T", "Formu Temizle", "Clear Form", "Formular leeren", "Очистить форму", "مسح النموذج", "Formê Paqij Bike", "清空表单", "Limpiar formulario", "Effacer le formulaire");
            Set("EmpHelp_ClearForm_D", "Giriş alanlarını temizleyip yeni kayıt için hazırlar.", "Clears all input boxes to prepare for adding a new employee.", "Leert alle Eingabefelder für eine neue Erfassung.", "Очищает поля для добавления нового сотрудника.", "يمسح الحقول للاستعداد لإدخال موظف جديد.", "Qadan paqij dike ji bo tomarkirina karmendekî nû.", "清空上方所有输入框以准备录入新员工。", "Limpia los campos para registrar un nuevo empleado.", "Vide les champs pour saisir un nouveau salarié.");

            Set("EmpHelp_SaveEmp_T", "Kaydet / Güncelle", "Save / Update", "Speichern / Aktualisieren", "Сохранить / Обновить", "حفظ / تحديث", "Tomar / Nû Bike", "保存 / 更新", "Guardar / Actualizar", "Enregistrer");
            Set("EmpHelp_SaveEmp_D", "Girilen bilgileri kaydeder; aynı ID varsa günceller.", "Saves the employee profile; updates existing record if ID already exists.", "Speichert die Mitarbeiterdaten oder aktualisiert einen bestehenden Eintrag.", "Сохраняет карточку сотрудника или обновляет существующую.", "يحفظ البيانات أو يحدث السجل إن كان الرقم موجوداً.", "Agahiyan tomar dike an heke ID hebe nû dike.", "保存当前填写的员工信息，如工号已存在则更新该档案。", "Guarda o actualiza la ficha según el ID.", "Enregistre ou met à jour la fiche du salarié.");

            Set("EmpHelp_DeleteEmp_T", "Personeli Sil", "Delete Employee", "Mitarbeiter löschen", "Удалить сотрудника", "حذف الموظف", "Karmend Jê Bibe", "删除员工", "Eliminar empleado", "Supprimer le salarié");
            Set("EmpHelp_DeleteEmp_D", "Seçili personeli listeden siler (Ayrılanlar için durumu 'Pasif' yapmanız önerilir).", "Removes selected employee (marking as 'Inactive' is recommended for former staff instead of deleting).", "Entfernt den ausgewählten Mitarbeiter (für Ausgeschiedene wird 'Inaktiv' empfohlen).", "Удаляет выбранного сотрудника (уволенных рекомендуется помечать как 'Уволен').", "يحذف الموظف المحدد (يفضل تغيير الحالة إلى غير نشط بدلاً من الحذف).", "Karmendê bijartî jê dibe (ji bo yên veqetiyan 'Neçalak' tê pêşniyarkirin).", "从列表中删除选中员工（对于离职人员，建议将状态设为离职而非删除）。", "Elimina al empleado seleccionado (se recomienda usar estado Inactivo).", "Supprime le salarié sélectionné (le statut Inactif est conseillé pour les sortants).");

            Set("EmpHelp_ListSearchName_T", "İsim / ID Arama", "Search Name / ID", "Name / ID suchen", "Поиск по имени / ID", "البحث بالاسم / الرقم", "Lêgerîna Nav / ID", "按姓名 / 工号筛选", "Buscar Nombre / ID", "Recherche Nom / ID");
            Set("EmpHelp_ListSearchName_D", "Personel listesinde isim veya ID yazarak anlık filtreleme yapar.", "Filters the employee table dynamically as you type name or ID.", "Filtert die Tabelle sofort beim Tippen von Name oder ID.", "Мгновенно фильтрует таблицу при вводе имени или ID.", "يصفي الجدول فوراً أثناء كتابة الاسم أو الرقم.", "Bi nivîsandina nav an ID lîsteyê tavilê parzûn dike.", "输入姓名或工号时实时筛选员工列表。", "Filtra la tabla al escribir el nombre o ID.", "Filtre la liste en direct par nom ou matricule.");

            Set("EmpHelp_ListSearchTc_T", "T.C. / Kimlik Arama", "Search National ID", "Ausweis-Nr. suchen", "Поиск по номеру документа", "البحث برقم الهوية", "Lêgerîna Nasnameyê", "按证件号筛选", "Buscar DNI / ID", "Recherche N° ID");
            Set("EmpHelp_ListSearchTc_D", "T.C. Kimlik numarasına göre anlık arama yapar.", "Filters the employee list by ID number.", "Filtert die Liste nach der Ausweisnummer.", "Фильтрует список сотрудников по номеру документа.", "يبحث في قائمة الموظفين حسب رقم الهوية.", "Li gorî hejmara nasnameyê lîsteyê parzûn dike.", "按身份证号或证件号实时检索员工。", "Filtra la lista por número de identificación.", "Filtre la liste par numéro d'identité.");

            Set("EmpHelp_ListFilterGroup_T", "Grup Filtresi", "Group Filter", "Gruppenfilter", "Фильтр по группе", "فلتر المجموعة", "Parzûna Komê", "班组筛选", "Filtro de grupo", "Filtre d'équipe");
            Set("EmpHelp_ListFilterGroup_D", "Listeyi seçilen çalışma grubuna göre süzer.", "Displays only employees belonging to the selected group.", "Zeigt nur Mitarbeiter der ausgewählten Gruppe.", "Показывает сотрудников только выбранной группы.", "يعرض موظفي المجموعة المحددة فقط.", "Tenê karmendên koma bijartî nîşan dide.", "只显示属于选定部门或工作组的员工。", "Muestra solo empleados del grupo seleccionado.", "Affiche uniquement les salariés de l'équipe choisie.");

            Set("EmpHelp_ListFilterStatus_T", "Durum Filtresi", "Status Filter", "Statusfilter", "Фильтр статуса", "فلتر الحالة", "Parzûna Rewşê", "状态筛选", "Filtro de estado", "Filtre de statut");
            Set("EmpHelp_ListFilterStatus_D", "Aktif, Pasif veya İzinli personelleri ayrı ayrı listeler.", "Filters employees by Active, Inactive, or On Leave status.", "Filtert nach Aktiv, Inaktiv oder Im Urlaub.", "Фильтрует сотрудников по статусу (Активен / Уволен / Отпуск).", "يصفي الموظفين حسب النشاط أو ترك العمل أو الإجازة.", "Karmendên çalak, neçalak an destûrî ji hev vediqetîne.", "按在职、离职或请假状态筛选员工。", "Filtra empleados por Activo, Inactivo o Permiso.", "Filtre les salariés par statut Actif, Inactif ou Congé.");

            // IrregularPunchesWindow ? Yardım Anahtarları
            Set("IrrHelp_Export_T", "Düzensiz Kayıtları Excel'e Aktar", "Export Irregular Logs", "Fehlbuchungen exportieren", "Экспорт нарушений в Excel", "تصدير المخالفات إلى Excel", "Lêdanên Çewt Veguhezîne Excel", "导出异常打卡记录", "Exportar fichajes irregulares", "Exporter les anomalies");
            Set("IrrHelp_Export_D", "Ekrandaki düzensiz parmak izi basımlarını T.C., Ad Soyad ve ikaz nedenleriyle Excel'e aktarır.", "Exports filtered irregular punches including ID, name, timestamps, and alert reasons to Excel.", "Exportiert die gefilterten Fehlbuchungen inkl. Ausweis-Nr., Zeiten und Hinweisen nach Excel.", "Выгружает список нарушений с временем и причинами в Excel.", "يصدر المخالفات المصفاة مع الأسباب والأوقات إلى Excel.", "Tomarên bêrêkûpêk bi sedem û demjimêran ve dişîne pelê Excel.", "将当前筛选的异常打卡详情及原因导出为 Excel 报表。", "Exporta a Excel los fichajes anómalos filtrados con sus motivos.", "Exporte les anomalies filtrées et leurs motifs vers Excel.");

            Set("IrrHelp_KpiTotal_T", "Toplam Düzensiz Basım", "Total Irregular Punches", "Gesamt Fehlbuchungen", "Всего нарушений", "إجمالي البصمات الناقصة", "Giştî Lêdanên Çewt", "异常打卡总数", "Total irregulares", "Total anomalies");
            Set("IrrHelp_KpiTotal_D", "Tek basım, geç kalma veya erken çıkma gibi tüm düzensiz kayıtların sayısıdır.", "Total count of records with missing out-punches, late arrivals, or early departures.", "Gesamtanzahl aller Datensätze mit Fehl-, Spät- oder Frühbuchungen.", "Общее число записей с пропусками выхода, опозданиями или ранними уходами.", "العدد الإجمالي للحالات غير المنتظمة.", "Hejmara giştî ya hemû qeydên bêrêkûpêk.", "包含漏打卡、迟到及早退的所有异常打卡总条数。", "Cantidad total de registros con incidencias de marcaje.", "Nombre total de journées présentant une anomalie.");

            Set("IrrHelp_KpiMissing_T", "Tek Basım (Çıkış Yok)", "Single Punch (No Out)", "Nur eine Buchung", "Нет отметки выхода", "بصمة فردية (لا خروج)", "Tenê Yek Lêdan (Derketin Tune)", "单次打卡（漏下班卡）", "Fichaje único (Sin salida)", "Pointage unique (Sans sortie)");
            Set("IrrHelp_KpiMissing_D", "Giriş yapıp çıkışta basmayan personel kayıtlarıdır.", "Records where employee punched in but did not punch out.", "Mitarbeiter, die gekommen sind, aber nicht ausgestempelt haben.", "Сотрудники, отметившие вход, но не отметившие выход.", "موظفون سجلوا الدخول ولم يسجلوا الخروج.", "Karmendên ku ketin lê derketin tomar nekirine.", "上班已打卡但下班未打卡的记录数。", "Registros con entrada pero sin fichaje de salida.", "Salariés ayant pointé l'entrée sans pointer la sortie.");

            Set("IrrHelp_KpiLateEarly_T", "Geç Giriş & Erken Çıkış", "Late & Early Leave", "Verspätung & Früh gehen", "Опоздания и ранний уход", "التأخير والخروج المبكر", "Dereng & Zû Derketin", "迟到与早退", "Retrasos y salidas ant.", "Retards & départs ant.");
            Set("IrrHelp_KpiLateEarly_D", "Vardiya başlangıcına geç kalan veya bitişten erken çıkan kayıt sayısıdır.", "Count of shifts with late check-in beyond tolerance or early departure.", "Anzahl der Schichten mit Verspätung oder verfrühtem Feierabend.", "Количество смен с опозданиями или ранним уходом.", "عدد الورديات التي شهدت تأخيراً أو خروجاً مبكراً.", "Hejmara nobetên bi derengmayîn an zû derketinê.", "超过宽限期迟到或提前下班的记录次数。", "Número de registros con retraso o salida anticipada.", "Nombre de pointages avec retard ou départ anticipé.");

            // ShiftWindow ? Yardım Anahtarları (21 adet)
            Set("ShfHelp_ShiftName_T", "Vardiya Adı", "Shift Name", "Schichtname", "Название смены", "اسم الوردية", "Navê Nobetê", "班次名称", "Nombre del turno", "Nom de l'horaire");
            Set("ShfHelp_ShiftName_D", "Çalışma planının tanıtıcı adıdır (Örn: Gündüz Standart, Gece Vardiyası).", "Descriptive name of the shift rule (e.g., Day Standard, Night Shift).", "Bezeichnung des Schichtplans (z. B. Tagschicht, Nachtschicht).", "Название рабочего графика (напр.: Дневная, Ночная).", "الاسم التعريفي للوردية (مثل: الوردية النهارية، الليلية).", "Navê danasîna plana xebatê.", "工作班次的标识名称（例如：标准白班、夜班）。", "Nombre identificativo del turno.", "Nom descriptif de la règle d'horaire.");

            Set("ShfHelp_ShiftHours_T", "Giriş & Çıkış Saatleri", "Start & End Hours", "Beginn & Ende", "Время начала и конца", "ساعات الدخول والخروج", "Demjimêrên Ketin û Derketinê", "上下班时间", "Horas de entrada y salida", "Heures d'entrée et sortie");
            Set("ShfHelp_ShiftHours_D", "Resmi iş başlangıç ve bitiş saatleridir (Örn: 08:30:00 - 18:00:00).", "Official scheduled shift start and end times (e.g., 08:30:00 - 18:00:00).", "Offizielle Arbeitsbeginn- und Endzeiten (z. B. 08:30:00 - 18:00:00).", "Официальное время начала и окончания смены (напр.: 08:30:00 - 18:00:00).", "ساعات بدء وانتهاء الدوام الرسمية.", "Saetên fermî yên destpêk û dawiya kar.", "规定的标准上下班时间（如 08:30:00 至 18:00:00）。", "Horario oficial de inicio y fin de jornada.", "Heures officielles de début et fin de poste.");

            Set("ShfHelp_ReqWorkLunch_T", "Zorunlu Çalışma & Mola", "Required Hours & Break", "Soll-Zeit & Pause", "Норма и перерыв", "ساعات العمل والاستراحة", "Xebata Pêwîst & Bêhnvedan", "应出勤工时与午休", "Jornada y pausa", "Durée & Pause");
            Set("ShfHelp_ReqWorkLunch_D", "Günlük tamamlanması gereken net çalışma saati ve mola kesinti süresidir (dk).", "Required daily net working hours and automatic break deduction in minutes.", "Tägliche Netto-Sollarbeitszeit und automatischer Pausenabzug in Minuten.", "Обязательная норма часов в день и продолжительность перерыва в минутах.", "صافي ساعات العمل اليومية المطلوبة ومدة الاستراحة بالدقائق.", "Saetên xebata pêwîst a rojane û dema bêhnvedanê.", "每日需完成的净工作小时数以及需扣除的休息时间（分钟）。", "Horas netas obligatorias y descanso diario en minutos.", "Durée de travail nette requise et temps de pause déduit (min).");

            Set("ShfHelp_Overnight_T", "Gece Vardiyası", "Overnight Shift", "Nachtschicht", "Ночная смена", "وردية ليلية", "Nobeta Şevê", "跨天夜班", "Turno nocturno", "Équipe de nuit");
            Set("ShfHelp_Overnight_D", "Vardiya bitişi ertesi güne sarkıyorsa (22:00 - 06:00 gibi) işaretlenmelidir.", "Enable if shift ends on the next calendar day (e.g., 22:00 - 06:00).", "Aktivieren, wenn die Schicht am Folgetag endet (z. B. 22:00 - 06:00).", "Включите, если смена заканчивается на следующий день (напр. 22:00 - 06:00).", "يُفعل إذا انتهت الوردية في اليوم التالي (مثل 22:00 - 06:00).", "Heke dawiya nobetê derbasî roja din dibe nîşan bikin.", "如果下班时间跨越零点到次日凌晨（如 22:00-06:00），请勾选此项。", "Marcar si el turno termina al día siguiente.", "À cocher si l'horaire se termine le lendemain matin.");

            Set("ShfHelp_GraceThreshold_T", "Tolerans & Mesai Eşiği", "Grace & Overtime Threshold", "Toleranz & Schwelle", "Допуск и порог перераб.", "التسامح وحد الإضافي", "Lêborîn & Sînorê Zêdekarî", "宽限期与加班起算阈值", "Margen y umbral extra", "Tolérance & Seuil HS");
            Set("ShfHelp_GraceThreshold_D", "Tolerans (dk): Geç sayılmama payı. Mesai Eşiği (dk): Bu sürenin altındaki fazlalıklar mesai sayılmaz.", "Grace (min): Allowed late leeway. OT Threshold (min): Minimum extra time required to count as overtime.", "Toleranz: Erlaubte Verspätung. Schwelle: Mindestdauer bevor Überstunden zählen.", "Допуск: разрешенное опоздание. Порог: минимум минут для зачета переработки.", "التسامح: مدة التأخير المسموحة. الحد: أقل مدة لاحتساب العمل الإضافي.", "Lêborîn: dema derengmayîna destûrdayî. Sînor: dema herî kêm ji bo zêdekarî.", "宽限(分)：允许迟到的分钟数；加班阈值(分)：低于此时长的延误不计入加班。", "Margen de cortesía y tiempo mínimo para contar horas extras.", "Marge de retard tolérée et durée minimale pour déclencher des heures supp.");

            Set("ShfHelp_OtLimits_T", "Günlük / Haftalık / Aylık Limit", "Daily / Weekly / Monthly Caps", "Tages- / Wochen- / Monatslimits", "Лимиты переработок", "حدود العمل الإضافي", "Sînorên Zêdekarîyê", "日 / 周 / 月 加班上限", "Límites diarios / mensuales", "Plafonds d'heures supp.");
            Set("ShfHelp_OtLimits_D", "İzin verilen azami fazla mesai saatleridir; üstü 'İptal / Aşan' sütununa ayrılır.", "Maximum allowed overtime hours per day/week/month; excess is split to Rejected/Capped.", "Maximal zulässige Überstunden; darüber liegende Zeiten werden getrennt ausgewiesen.", "Максимум допустимой переработки за день/неделю/месяц.", "الحد الأقصى المسموح به للعمل الإضافي يومياً وأسبوعياً وشهرياً.", "Saetên herî zêde yên zêdekarîya destûrdayî.", "允许核准的每日/每周/每月最大加班小时数，超出部分计入超额扣除。", "Límite máximo de horas extras permitidas por día, semana o mes.", "Plafonds d'heures supplémentaires autorisées par jour, semaine et mois.");

            Set("ShfHelp_DupSec_T", "Mükerrer Basım Filtresi", "Duplicate Punch Filter", "Mehrfachbuchungs-Filter", "Фильтр повторных отметок", "فلتر البصمة المكررة", "Parzûna Lêdana Dûbare", "防重复打卡间隔", "Filtro de fichaje duplicado", "Filtre anti-doublon");
            Set("ShfHelp_DupSec_D", "Art arda belirtilen saniye içindeki tekrar okutmaları tek basım olarak birleştirir.", "Ignores accidental double punches within this number of seconds (default 60s).", "Fasst versehentliche Mehrfachbuchungen innerhalb dieser Sekunden zu einer Buchung zusammen.", "Объединяет случайные повторные отметки в течение указанных секунд.", "يتجاهل البصمات المكررة عن طريق الخطأ خلال هذه الثواني.", "Lêdanên dubare yên di nav van çirkeyan de wek yek tomar dike.", "在此秒数内连续重复刷卡只记为有效一次（默认 60 秒）。", "Ignora fichajes repetidos dentro de los segundos indicados.", "Ignore les pointages successifs rapprochés dans ce délai en secondes.");

            Set("ShfHelp_TargetGrp_T", "Hedef Grup / Statü", "Target Group / Status", "Zielgruppe / Status", "Целевая группа", "المجموعة المستهدفة", "Koma Armanc", "适用班组 / 类型", "Grupo objetivo", "Équipe cible");
            Set("ShfHelp_TargetGrp_D", "Bu kuralın otomatik uygulanacağı çalışma grubu veya statüdür (Tümü, Taşeron, Üretim vb.).", "Work group or employment type this shift applies to automatically.", "Gruppe oder Beschäftigungsart, für die diese Schicht automatisch gilt.", "Группа или тип занятости, для которых действует это правило.", "المجموعة أو حالة التوظيف التي تنطبق عليها هذه القاعدة.", "Koma xebatê an statuya ku ev rêzik jê re derbas dibe.", "该班次规则默认匹配的部门或用工类型。", "Grupo o contrato al que se aplica esta regla.", "Équipe ou contrat auquel cette règle s'applique.");

            Set("ShfHelp_MorningOt_T", "Sabah Erken Mesai", "Early Morning Overtime", "Früh-Überstunden", "Утренняя переработка", "إضافي الصباح الباكر", "Zêdekarîya Sibehê", "早班提前加班", "Extras por entrada temprana", "HS arrivée anticipée");
            Set("ShfHelp_MorningOt_D", "Vardiya saatinden erken gelenlerin en fazla kaç saat sabah mesaisi alabileceğini belirler.", "Controls whether early arrivals count toward overtime and caps the maximum morning OT hours.", "Steuert, ob frühes Erscheinen als Überstunden zählt und legt das Maximum fest.", "Учет раннего прихода в переработку и максимальное число утренних часов.", "يحدد احتساب الحضور المبكر كإضافي والحد الأقصى له.", "Kontrol dike ka zû hatin wek zêdekarî tê hesibandin an na.", "设置提前到岗是否计入加班及每日最多可计入的早班加班小时数。", "Define si llegar antes de hora cuenta como extra y su límite.", "Active et plafonne les heures supplémentaires effectuées avant l'heure prévue.");

            Set("ShfHelp_EveningWindow_T", "Akşam Mesai Penceresi", "Evening Overtime Window", "Abend-Überstundenfenster", "Окно вечерней переработки", "نافذة الإضافي المسائي", "Pencereya Zêdekarîya Êvarê", "晚间加班窗口", "Ventana de extras tarde", "Plage d'heures supp. soir");
            Set("ShfHelp_EveningWindow_D", "İş çıkışı sonrasında fazla mesainin geçerli olduğu saat aralığıdır.", "Start and cutoff times within which evening overtime is recognized.", "Zeitspanne nach Feierabend, in der Überstunden anerkannt werden.", "Временной интервал после смены, в котором учитывается переработка.", "الفترة الزمنية المقبولة للعمل الإضافي بعد انتهاء الدوام.", "Dema piştî kar ku zêdekarî tê de tê pejirandin.", "下班后允许计入加班的有效时间起止范围。", "Rango horario tras la salida válido para horas extras.", "Plage horaire après la fin de poste prise en compte pour les heures supp.");

            Set("ShfHelp_ExcludeNight_T", "Gece Mesaisi Kısıtı", "Exclude Overnight OT", "Nacht-Überstunden streichen", "Исключить ночные после 24:00", "استبعاد إضافي منتصف الليل", "Zêdekarîya Piştî Nîvê Şevê Jê Bibe", "排除跨夜加班", "Excluir extras tras medianoche", "Exclure HS de nuit");
            Set("ShfHelp_ExcludeNight_D", "Gece 24:00 sonrasına taşan sürelerin fazla mesaiye eklenmesini engeller.", "Cuts off overtime calculation at midnight (24:00) so post-midnight hours are excluded.", "Beendet die Überstundenberechnung um 24:00 Uhr.", "Не учитывает переработки, переходящие за 24:00.", "يستبعد الساعات الممتدة بعد منتصف الليل من العمل الإضافي.", "Demjimêrên piştî nîvê şevê wekî zêdekarî nahesibîne.", "开启后将自动截断零点 (24:00) 之后的加班时间。", "Corta las horas extras a partir de la medianoche.", "Exclut les heures supplémentaires effectuées après minuit.");

            Set("ShfHelp_DisableLimits_T", "Limitsiz Fazla Mesai", "Unlimited Overtime", "Ohne Limit", "Без лимитов", "عمل إضافي بلا حدود", "Zêdekarîya Bê Sînor", "不设上限（全额计算）", "Sin límites de extras", "Sans plafond d'heures supp.");
            Set("ShfHelp_DisableLimits_D", "Günlük, haftalık, aylık tavanları kaldırır; çalışılan tüm fazla mesaiyi onaylar.", "Bypasses daily, weekly, monthly caps and window cutoffs so all overtime worked is approved.", "Hebt alle Tages-, Wochen- und Monatslimits auf; alle geleisteten Überstunden zählen.", "Отключает все дневные, недельные и месячные лимиты.", "يلغي كافة القيود اليومية والشهرية ويعتمد كامل ساعات العمل الإضافي.", "Hemû sînorên rojane, heftane û mehane radike.", "取消日、周、月上限及时间段截断，员工实际加班全部计入核准工时。", "Anula todos los límites diarios, semanales y mensuales.", "Supprime tous les plafonds : toutes les heures effectuées sont validées.");

            Set("ShfHelp_ApplyAll_T", "Gruba Otomatik Uygula", "Auto-Apply to Group", "Automatisch anwenden", "Автоприменение", "تطبيق تلقائي", "Bixweber Bicîh Bîne", "自动匹配组别员工", "Aplicar automáticamente", "Application automatique");
            Set("ShfHelp_ApplyAll_D", "Hedef gruptaki/statüdeki çalışanların hesaplamasında otomatik olarak bu kural kullanılır.", "Employees matching the target group/status automatically inherit this shift rule.", "Mitarbeiter der Zielgruppe nutzen diese Regel automatisch.", "Сотрудники указанной группы автоматически используют это правило.", "يرث موظفو المجموعة المحددة هذه القاعدة تلقائياً.", "Karmendên di koma armanc de bixweber vê rêzikê bi kar tînin.", "符合目标班组或用工类型的员工自动套用此规则。", "Los empleados del grupo heredan esta regla automáticamente.", "Les salariés de l'équipe cible utilisent automatiquement cette règle.");

            Set("ShfHelp_Rates_T", "Mesai Çarpan Katsayıları", "Overtime Multipliers", "Überstunden-Faktoren", "Коэффициенты переработки", "معاملات العمل الإضافي", "Katsayîyên Zêdekarîyê", "加班倍率系数", "Multiplicadores de extras", "Taux de majoration");
            Set("ShfHelp_Rates_D", "Hafta içi (örn: 1.5), Hafta sonu (2.0) ve Resmi Tatil (2.0) hakediş çarpanlarıdır.", "Multipliers applied to approved overtime on Weekdays (e.g. 1.5x), Weekends (2.0x), and Holidays.", "Faktoren für Werktag (z.B. 1.5), Wochenende (2.0) und Feiertag (2.0).", "Коэффициенты оплаты за переработки в будни, выходные и праздники.", "معاملات الاحتساب لأيام العمل والعطلات الأسبوعية والرسمية.", "Katsayîyên ji bo rojên kar, dawiya hefte û betlaneyan.", "核准加班小时对应的折算倍率（如工作日 1.5 倍、周末 2.0 倍）。", "Coeficientes aplicables en días laborables, fines de semana y festivos.", "Coefficients multiplicateurs pour semaine, week-end et jours fériés.");

            Set("ShfHelp_Multipliers_T", "Mesai Yuvarlama", "Overtime Rounding", "Überstunden-Rundung", "Округление переработки", "تقريب الوقت الإضافي", "Dorvegera Zêdekarîyê", "加班取整规则", "Redondeo de extras", "Arrondi des heures supp.");
            Set("ShfHelp_Multipliers_D", "Fazla mesai süresinin kaç dakikalık dilimlere (0, 15, 30, 60 dk) yuvarlanacağını belirler.", "Rounds earned overtime to intervals of 0, 15, 30, or 60 minutes for clean payroll calculation.", "Rundet Überstunden für die Abrechnung auf 15-, 30- oder 60-Minuten-Schritte.", "Округляет итоговую переработку кратно 15, 30 или 60 минутам.", "يقرب ساعات العمل الإضافي إلى أقرب 15 أو 30 أو 60 دقيقة.", "Dema zêdekarîyê li gorî 15, 30 an 60 xulekan digerîne.", "设置加班工时按 0、15、30 或 60 分钟步长取整核算。", "Redondea las horas extras en bloques de 15, 30 o 60 minutos.", "Arrondit les heures supplémentaires par tranches de 15, 30 ou 60 minutes.");

            Set("ShfHelp_Retro_T", "Geçmiş Veri Davranışı", "Retroactive Rule Mode", "Umgang mit Altdaten", "Режим обновления истории", "سلوك التعديل بأثر رجعي", "Rêbaza Daneyên Raborî", "历史数据更新策略", "Actualización retroactiva", "Mode rétroactif");
            Set("ShfHelp_Retro_D", "Geçmişi de güncelle derseniz tüm aylar yeniden hesaplanır; Eski veriler korunsun derseniz yeni kural açılır.", "Update Past recalculates all months with changes; Keep Past creates a new rule version preserving history.", "Vergangenheit aktualisieren berechnet alte Monate neu; Alte Daten behalten legt eine neue Version an.", "Обновить прошлое — пересчитает все периоды; Сохранить — создаст новое правило.", "تحديث الماضي يعيد حساب الأشهر السابقة؛ حفظ القديم ينشئ قاعدة جديدة.", "Nûkirina raborî hemû mehan hesab dike; Parastin rêzikeke nû vedike.", "选择更新历史将重算过往报表；选择保留历史则另存新版本供后续使用。", "Actualizar pasado recalcula todo; mantener pasado crea una nueva versión.", "Mettre à jour recalcule l'historique ; conserver crée une nouvelle version.");

            Set("ShfHelp_Clear_T", "Formu Temizle", "Clear Shift Form", "Formular zurücksetzen", "Очистить форму", "مسح النموذج", "Formê Paqij Bike", "重置表单", "Limpiar formulario", "Effacer le formulaire");
            Set("ShfHelp_Clear_D", "Yeni bir vardiya kuralı oluşturmak için alanları varsayılanlara döndürür.", "Resets all fields back to defaults to create a new shift rule.", "Setzt die Eingabefelder auf Standardwerte zurück.", "Сбрасывает поля для создания нового правила.", "يعيد الحقول إلى القيم الافتراضية.", "Hemû qadan vedigerîne nirxên bingehîn.", "将表单重置为默认值以新建班次。", "Restablece los valores para crear un nuevo turno.", "Réinitialise les champs pour créer un nouvel horaire.");

            Set("ShfHelp_Delete_T", "Vardiyayı Sil", "Delete Shift", "Schicht löschen", "Удалить смену", "حذف الوردية", "Nobetê Jê Bibe", "删除班次", "Eliminar turno", "Supprimer l'horaire");
            Set("ShfHelp_Delete_D", "Tablodan seçilen vardiya kuralını kalıcı olarak siler.", "Permanently deletes the selected shift rule from the database.", "Löscht die ausgewählte Schichtregel dauerhaft.", "Удаляет выбранное правило смены из базы.", "يحذف قاعدة الوردية المحددة نهائياً.", "Rêzika nobetê ya bijartî ji daneyê jê dibe.", "从数据库中永久删除选中的班次规则。", "Elimina permanentemente el turno seleccionado.", "Supprime définitivement la règle sélectionnée.");

            Set("ShfHelp_Save_T", "Vardiyayı Kaydet", "Save Shift Rule", "Schicht speichern", "Сохранить правило", "حفظ الوردية", "Nobetê Tomar Bike", "保存班次", "Guardar turno", "Enregistrer l'horaire");
            Set("ShfHelp_Save_D", "Girdiğiniz vardiya ve mesai kurallarını veritabanına kaydeder.", "Saves or updates the shift hours and overtime rules in the database.", "Speichert oder aktualisiert die Schicht- und Überstundenregeln.", "Сохраняет или обновляет правило смены и переработок.", "يحفظ أو يحدث ساعات الوردية وقواعد العمل الإضافي.", "Saet û rêzikên nobetê di daneyê de tomar dike.", "将班次时间与加班规则保存至数据库。", "Guarda o actualiza las reglas del turno.", "Enregistre ou met à jour l'horaire et ses règles.");

            Set("ShfHelp_PresetDay_T", "Hazır Sabit Gündüz Şablonu", "Standard Day Shift Preset", "Standard-Tagschicht-Vorlage", "Шаблон дневной смены", "قالب الوردية النهارية", "Şablona Nobeta Rojê", "标准白班模板", "Plantilla de turno diurno", "Modèle d'horaire de jour");
            Set("ShfHelp_PresetDay_D", "08:00 - 17:00 sabit mesai, 1 saat yemek molası ve standart fazla mesai katsayılarını forma tek tıkla doldurur.", "Fills in a standard 08:00–17:00 day shift with a 1-hour lunch break and default overtime multipliers.", "Füllt eine Standard-Tagschicht (08:00–17:00) mit 1 Std. Pause und Standard-Überstundenfaktoren aus.", "Заполняет стандартную дневную смену 08:00–17:00 с часовым перерывом и коэффициентами переработки.", "يملأ النموذج بوردية نهارية قياسية من 08:00 إلى 17:00 مع استراحة غداء ساعة ومعاملات العمل الإضافي.", "Nobeta rojê ya standard (08:00–17:00), navbera xwarinê ya 1 saetê û rêjeyên mesaiya zêde tije dike.", "一键填入 08:00–17:00 标准白班、1小时午休和默认加班倍率。", "Rellena un turno diurno estándar de 08:00 a 17:00 con 1 hora de almuerzo y multiplicadores estándar.", "Pré-remplit un horaire de jour standard 08:00–17:00 avec 1 h de pause et les coefficients par défaut.");
            Set("ShfHelp_PresetNight_T", "Hazır Gece Vardiyası Şablonu", "Night Shift (Overnight) Preset", "Nachtschicht-Vorlage", "Шаблон ночной смены", "قالب الوردية الليلية", "Şablona Nobeta Şevê", "夜班（跨日）模板", "Plantilla de turno nocturno", "Modèle d'horaire de nuit");
            Set("ShfHelp_PresetNight_D", "22:00 - 06:00 gece vardiyası ayarlarını ve gece yarısı aşımı (geceye taşma) seçeneğini otomatik doldurur.", "Fills in a 22:00–06:00 night shift and automatically enables midnight-crossing (overnight) calculation.", "Füllt eine Nachtschicht (22:00–06:00) aus und aktiviert automatisch die Tageswechsel-Berechnung.", "Заполняет ночную смену 22:00–06:00 и автоматически включает расчёт перехода через полночь.", "يملأ وردية ليلية من 22:00 إلى 06:00 ويفعّل حساب تخطي منتصف الليل تلقائياً.", "Nobeta şevê ya 22:00–06:00 û vebijarka derbasbûna nîvê şevê bixweber tije dike.", "自动填入 22:00–06:00 夜班规则并启用跨午夜计算。", "Rellena un turno nocturno de 22:00 a 06:00 y activa el cálculo de cruce de medianoche.", "Pré-remplit un horaire de nuit 22:00–06:00 et active le calcul de passage après minuit.");
            Set("ShfHelp_PresetPartTime_T", "Hazır Part-Time / Yarım Gün Şablonu", "Part-Time Shift Preset", "Teilzeit-Vorlage", "Шаблон неполного дня", "قالب الدوام الجزئي", "Şablona Part-Time", "兼职/半日班模板", "Plantilla de media jornada", "Modèle à temps partiel");
            Set("ShfHelp_PresetPartTime_D", "Kısa çalışma saatleri ve esnek mola ayarlarıyla yarı zamanlı (Part-Time) vardiya şablonunu yükler.", "Loads a shorter part-time schedule with adjusted required work duration and break settings.", "Lädt eine verkürzte Teilzeit-Schichtvorlage mit angepassten Soll- und Pausenwerten.", "Загружает шаблон неполного рабочего дня с уменьшенной нормой часов и перерыва.", "يحمل قالب دوام جزئي بساعات عمل مطلوبة أقل وإعدادات استراحة مناسبة.", "Şablona xebata nîv-rojî bi saetên kêm û navbera kurt bar dike.", "加载工作时长较短且休息时间匹配的兼职班次模板。", "Carga una plantilla de media jornada con duración y descanso ajustados.", "Charge un modèle à temps partiel avec durée requise et pause adaptées.");
            Set("ShfHelp_PresetEarly_T", "Erken Mesai Destekli Şablon", "Early + Overtime Shift Preset", "Frühschicht + Überstunden-Vorlage", "Шаблон с утренней переработкой", "قالب العمل الإضافي الصباحي", "Şablona Mesaiya Zû", "早到+加班班次模板", "Plantilla con horas extra tempranas", "Modèle avec heures sup. matinales");
            Set("ShfHelp_PresetEarly_D", "Vardiya başlangıcından önce erken gelen personelin sabah ek süresinin de mesaiye eklenmesini sağlayan hazır ayarı yükler.", "Enables early-arrival morning overtime counting alongside standard evening overtime.", "Aktiviert die Anrechnung von Früh-Überstunden vor Schichtbeginn zusätzlich zu Abend-Überstunden.", "Включает учёт утренних переработок до начала смены наряду с вечерними.", "يفعّل احتساب العمل الإضافي الصباحي قبل بدء الوردية إلى جانب الإضافي المسائي.", "Hesabkirina mesaiya zû ya berî destpêka nobetê ligel ya êvarê çalak dike.", "启用班前早到加班统计，并与班后加班规则合并计算。", "Activa el cómputo de horas extra matinales antes del turno junto con las de tarde.", "Active le décompte des heures supplémentaires matinales avant la prise de poste.");
        }

        public static string GetMonthName(int month)
        {
            if (month < 1 || month > 12) return "";
            return Get($"Month_{month}");
        }

        public static string TranslateEmployeeStatus(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return Get("EmpStatus_Active");
            string s = raw.Trim();
            if (s.Equals("Aktif", StringComparison.OrdinalIgnoreCase) || s.Equals("Active", StringComparison.OrdinalIgnoreCase))
                return Get("EmpStatus_Active");
            if (s.IndexOf("Pasif", StringComparison.OrdinalIgnoreCase) >= 0 || s.IndexOf("Ayrıl", StringComparison.OrdinalIgnoreCase) >= 0)
                return Get("EmpStatus_Passive");
            if (s.IndexOf("İzin", StringComparison.OrdinalIgnoreCase) >= 0)
                return Get("EmpStatus_OnLeave");
            return raw;
        }

        public static string CanonicalEmployeeStatusFromIndex(int index)
        {
            if (index == 1) return "Pasif (Ayrıldı)";
            if (index == 2) return "İzinli";
            return "Aktif";
        }

        public static int StatusIndexFromCanonical(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return 0;
            if (raw.IndexOf("Pasif", StringComparison.OrdinalIgnoreCase) >= 0 || raw.IndexOf("Ayrıl", StringComparison.OrdinalIgnoreCase) >= 0) return 1;
            if (raw.IndexOf("İzin", StringComparison.OrdinalIgnoreCase) >= 0) return 2;
            return 0;
        }

        private static readonly (string Canonical, string Key)[] BuiltInGroups = new[]
        {
            ("Genel", "Grp_General"),
            ("Üretim", "Grp_Production"),
            ("Yönetim", "Grp_Management"),
            ("Ofis / Muhasebe", "Grp_OfficeAccounting"),
            ("Saha / Sevkiyat", "Grp_FieldLogistics"),
            ("Güvenlik", "Grp_Security"),
            ("Montaj / Kalite", "Grp_AssemblyQuality"),
            ("Tümü", "AllGroupTarget")
        };

        private static readonly (string Canonical, string Key)[] BuiltInTypes = new[]
        {
            ("Kadrolu", "EmpType_Permanent"),
            ("Taşeron", "EmpType_Subcontractor"),
            ("Sözleşmeli", "EmpType_Contract"),
            ("Stajyer", "EmpType_Intern"),
            ("Yevmiyeli", "EmpType_DailyWage"),
            ("Dış Kaynak", "EmpType_Outsource"),
            ("Ziyaretçi", "EmpType_Visitor"),
            ("Tümü", "AllGroupTarget")
        };

        public static string TranslateGroupName(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return Get("Grp_General");
            foreach (var item in BuiltInGroups)
            {
                if (string.Equals(raw.Trim(), item.Canonical, StringComparison.OrdinalIgnoreCase))
                    return Get(item.Key);
            }
            return raw;
        }

        public static string CanonicalGroupName(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "Genel";
            string t = text.Trim();
            foreach (var item in BuiltInGroups)
            {
                if (string.Equals(t, item.Canonical, StringComparison.OrdinalIgnoreCase))
                    return item.Canonical;
                foreach (var langDict in Translations.Values)
                {
                    if (langDict.TryGetValue(item.Key, out string val) && string.Equals(t, val, StringComparison.OrdinalIgnoreCase))
                        return item.Canonical;
                }
            }
            return t;
        }

        public static string TranslateEmploymentType(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return Get("EmpType_Permanent");
            foreach (var item in BuiltInTypes)
            {
                if (string.Equals(raw.Trim(), item.Canonical, StringComparison.OrdinalIgnoreCase))
                    return Get(item.Key);
            }
            return raw;
        }

        public static string CanonicalEmploymentType(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "Kadrolu";
            string t = text.Trim();
            foreach (var item in BuiltInTypes)
            {
                if (string.Equals(t, item.Canonical, StringComparison.OrdinalIgnoreCase))
                    return item.Canonical;
                foreach (var langDict in Translations.Values)
                {
                    if (langDict.TryGetValue(item.Key, out string val) && string.Equals(t, val, StringComparison.OrdinalIgnoreCase))
                        return item.Canonical;
                }
            }
            return t;
        }

        public static string TranslateEmployeeName(string raw, string badgeNumber = null)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return string.IsNullOrWhiteSpace(badgeNumber) ? "" : string.Format(Get("DefaultEmpPrefix"), badgeNumber);

            string t = raw.Trim();
            if (t.StartsWith("Personel ", StringComparison.OrdinalIgnoreCase))
            {
                string idPart = t.Substring("Personel ".Length).Trim();
                return string.Format(Get("DefaultEmpPrefix"), idPart);
            }
            return raw;
        }

        public static string TranslateShiftName(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "";
            if (raw.StartsWith("Firma Standart Mesai", StringComparison.OrdinalIgnoreCase))
            {
                string suffix = raw.Substring("Firma Standart Mesai".Length);
                return Get("DefaultShiftStandard") + suffix;
            }
            if (raw.StartsWith("Gece Vardiyası", StringComparison.OrdinalIgnoreCase))
            {
                string suffix = raw.Substring("Gece Vardiyası".Length);
                return Get("DefaultShiftNight") + suffix;
            }
            if (raw.StartsWith("Vardiya ", StringComparison.OrdinalIgnoreCase))
            {
                string idPart = raw.Substring("Vardiya ".Length).Trim();
                return $"{Get("Col_Shift")} {idPart}";
            }
            return raw;
        }
    }
}
