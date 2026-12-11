using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace HousingRental
{
    internal class Program
    {
        const string CsvSeparator = ";";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const int Capacity = 100;

            int[] ids = new int[Capacity];
            string[] addresses = new string[Capacity];
            int[] roomsCounts = new int[Capacity];
            double[] areas = new double[Capacity];
            int[] floors = new int[Capacity];
            double[] monthlyPrices = new double[Capacity];
            DateTime[] publicationDates = new DateTime[Capacity];
            bool[] isRentedFlags = new bool[Capacity];
            int[] districtIds = new int[Capacity];

            int count = 0;
            int nextId = 1;

            const int DistrictCapacity = 20;

            int[] distIds = new int[DistrictCapacity];
            string[] distNames = new string[DistrictCapacity];
            bool[] distActive = new bool[DistrictCapacity];

            int distCount = 0;
            int nextDistId = 1;

            const int UserCapacity = 50;

            int[] userIds = new int[UserCapacity];
            string[] logins = new string[UserCapacity];
            int[] hashes = new int[UserCapacity];
            string[] fullNames = new string[UserCapacity];
            string[] roles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];

            int userCount = 0;
            int nextUserId = 1;

            bool hasUnsavedChanges = false;

            Console.WriteLine($"Каталог збереження файлів даних: {AppContext.BaseDirectory}");
            LoadAllData(
                ids, addresses, roomsCounts, areas, floors, monthlyPrices,
                publicationDates, isRentedFlags, districtIds, ref count, ref nextId, Capacity,
                distIds, distNames, distActive, ref distCount, ref nextDistId, DistrictCapacity,
                userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity,
                ref hasUnsavedChanges, isStartup: true);
            Console.WriteLine();

            bool appRunning = true;

            while (appRunning)
            {
                int currentUserIndex = AuthenticateUser(
                    userIds, logins, hashes, fullNames, roles, userActive,
                    ref userCount, ref nextUserId, UserCapacity, ref hasUnsavedChanges);

                if (currentUserIndex == -1)
                {
                    if (!ConfirmExitWithSave(
                        ids, addresses, roomsCounts, areas, floors, monthlyPrices,
                        publicationDates, isRentedFlags, districtIds, count,
                        distIds, distNames, distActive, distCount,
                        userIds, logins, hashes, fullNames, roles, userActive, userCount,
                        ref hasUnsavedChanges))
                    {
                        continue;
                    }

                    appRunning = false;
                    ShowGoodbye();
                    break;
                }

                bool sessionActive = true;

                while (sessionActive)
                {
                    string currentRole = roles[currentUserIndex];
                    string currentLogin = logins[currentUserIndex];
                    ShowRoleMenu(currentLogin, fullNames[currentUserIndex], currentRole, hasUnsavedChanges);
                    string choice = Normalize(Console.ReadLine());
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            PrintAllListings(
                                ids, addresses, roomsCounts, areas, floors,
                                monthlyPrices, publicationDates, isRentedFlags, districtIds,
                                count, distIds, distNames, distCount);
                            Pause();
                            break;
                        case "2":
                            AddListing(
                                ids, addresses, roomsCounts, areas, floors,
                                monthlyPrices, publicationDates, isRentedFlags, districtIds,
                                ref count, ref nextId, Capacity,
                                distIds, distNames, distActive, distCount,
                                currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "3":
                            HandleSearchMenu(
                                ids, addresses, roomsCounts, areas, floors,
                                monthlyPrices, publicationDates, isRentedFlags, districtIds,
                                count, distIds, distNames, distCount);
                            Pause();
                            break;
                        case "4":
                            EditListing(
                                ids, addresses, roomsCounts, areas, floors,
                                monthlyPrices, publicationDates, isRentedFlags, districtIds,
                                count, distIds, distNames, distActive, distCount,
                                currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "5":
                            DeleteListing(
                                ids, addresses, roomsCounts, areas, floors,
                                monthlyPrices, publicationDates, isRentedFlags, districtIds,
                                ref count, currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "6":
                            HandlePivotTableMenu(
                                districtIds, roomsCounts, monthlyPrices, count,
                                distIds, distNames, distCount);
                            Pause();
                            break;
                        case "7":
                            SaveAllData(
                                ids, addresses, roomsCounts, areas, floors, monthlyPrices,
                                publicationDates, isRentedFlags, districtIds, count,
                                distIds, distNames, distActive, distCount,
                                userIds, logins, hashes, fullNames, roles, userActive, userCount,
                                ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "8":
                            HandleReloadFromFiles(
                                ids, addresses, roomsCounts, areas, floors, monthlyPrices,
                                publicationDates, isRentedFlags, districtIds, ref count, ref nextId, Capacity,
                                distIds, distNames, distActive, ref distCount, ref nextDistId, DistrictCapacity,
                                userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity,
                                ref hasUnsavedChanges, currentRole);
                            Pause();
                            break;
                        case "9":
                            HandleCsvMenu(
                                ids, addresses, roomsCounts, areas, floors,
                                monthlyPrices, publicationDates, isRentedFlags, districtIds,
                                ref count, ref nextId, Capacity,
                                distIds, distNames, distActive, ref distCount, ref nextDistId, DistrictCapacity,
                                currentRole, currentLogin, ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "10":
                            SeedDemoListings(
                                ids, addresses, roomsCounts, areas, floors,
                                monthlyPrices, publicationDates, isRentedFlags, districtIds,
                                ref count, ref nextId, Capacity, currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "11": ShowAbout(); Pause(); break;
                        case "12":
                            ShowSummary(ids, monthlyPrices, areas, districtIds, count);
                            Pause();
                            break;
                        case "13":
                            HandleDistrictsMenu(
                                distIds, distNames, distActive,
                                ref distCount, ref nextDistId, DistrictCapacity,
                                currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "14":
                            RunEncodingExperiment();
                            Pause();
                            break;
                        case "15":
                            ChangePassword(hashes, currentUserIndex, ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "99":
                            Console.WriteLine($"Вихід із облікового запису «{currentLogin}».");
                            sessionActive = false;
                            Pause();
                            break;
                        case "0":
                            if (!ConfirmExitWithSave(
                                ids, addresses, roomsCounts, areas, floors, monthlyPrices,
                                publicationDates, isRentedFlags, districtIds, count,
                                distIds, distNames, distActive, distCount,
                                userIds, logins, hashes, fullNames, roles, userActive, userCount,
                                ref hasUnsavedChanges))
                            {
                                Pause();
                                break;
                            }
                            sessionActive = false;
                            appRunning = false;
                            ShowGoodbye();
                            break;
                        default:
                            ShowInvalidChoice();
                            Pause();
                            break;
                    }
                }
            }
        }

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static string EscapeCsv(string value)
        {
            if (value == null) return "";

            bool needQuotes = value.Contains(CsvSeparator)
                || value.Contains("\"")
                || value.Contains("\n")
                || value.Contains("\r");

            if (!needQuotes) return value;

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static string[] SplitCsvLine(string line, char separator, out bool hasUnclosedQuotes)
        {
            hasUnclosedQuotes = false;

            int fieldCount = 1;
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == separator && !inQuotes)
                {
                    fieldCount++;
                }
            }

            if (inQuotes)
            {
                hasUnclosedQuotes = true;
                return new string[0];
            }

            string[] fields = new string[fieldCount];
            int fieldIndex = 0;
            StringBuilder current = new StringBuilder();
            inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == separator && !inQuotes)
                {
                    fields[fieldIndex++] = current.ToString();
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            fields[fieldIndex] = current.ToString();
            return fields;
        }

        static void AppendImportLog(
            string entityName, string fileName, string actorLogin, string modeDesc,
            int totalRead, int accepted, int updated, int duplicatesSkipped,
            int rejected, int overflowSkipped, string[] rejectReasons, int rejectLogCount)
        {
            string logPath = PathTo("import_log.txt");
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] Сутність: {entityName} | Файл: {fileName} | Користувач: {actorLogin}");
                sb.AppendLine($"  Режим: {modeDesc}");
                sb.AppendLine($"  Прочитано: {totalRead} | Додано: {accepted} | Оновлено: {updated} | Пропущено дублікатів: {duplicatesSkipped} | Відкинуто з помилками: {rejected} | Переповнення: {overflowSkipped}");
                for (int i = 0; i < rejectLogCount; i++)
                {
                    sb.AppendLine($"    - {rejectReasons[i]}");
                }
                sb.AppendLine(new string('-', 72));
                File.AppendAllText(logPath, sb.ToString(), new UTF8Encoding(true));
                Console.WriteLine($"Протокол імпорту збережено у файл: {logPath}");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Попередження: не вдалося записати протокол у import_log.txt ({e.Message}).");
            }
        }

        static void HandleCsvMenu(
            int[] ids, string[] addresses, int[] roomsCounts,
            double[] areas, int[] floors, double[] monthlyPrices,
            DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds,
            ref int count, ref int nextId, int capacity,
            int[] distIds, string[] distNames, bool[] distActive,
            ref int distCount, ref int nextDistId, int distCapacity,
            string currentRole, string currentLogin, ref bool hasUnsavedChanges)
        {
            Console.WriteLine("=== Обмін даними у форматі CSV ===");
            Console.WriteLine("  1 - Експортувати оголошення у CSV (listings.csv)");
            Console.WriteLine("  2 - Імпортувати оголошення з CSV (listings.csv)");
            Console.WriteLine("  3 - Експортувати довідник районів у CSV (districts.csv)");
            Console.WriteLine("  4 - Імпортувати довідник районів із CSV (districts.csv)");
            int action = ReadInt("Ваш вибір (1 - 4): ", 1, 4);
            Console.WriteLine();

            if (action == 1)
            {
                ExportListingsCsv(
                    ids, addresses, roomsCounts, areas, floors,
                    monthlyPrices, publicationDates, isRentedFlags, districtIds, count);
            }
            else if (action == 2)
            {
                if (!IsAdmin(currentRole))
                {
                    Console.WriteLine("Відмовлено в доступі: імпорт оголошень із CSV доступний лише адміністратору.");
                    return;
                }

                Console.WriteLine("Оберіть режим імпорту оголошень:");
                Console.WriteLine("  1 - Додати прочитані записи до наявних у сховищі");
                Console.WriteLine("  2 - Замінити все поточне сховище записами з файлу");
                int mode = ReadInt("Ваш вибір (1 або 2): ", 1, 2);
                bool replaceExisting = (mode == 2);

                int duplicatePolicy = 1;
                if (!replaceExisting && count > 0)
                {
                    Console.WriteLine("\nЯк поводитися при збігу ключа (Адреса + Код району)?");
                    Console.WriteLine("  1 - Пропускати дублікати (залишати наявний запис без змін)");
                    Console.WriteLine("  2 - Оновлювати наявний запис даними з CSV");
                    duplicatePolicy = ReadInt("Ваш вибір (1 або 2): ", 1, 2);
                }
                Console.WriteLine();

                ImportListingsCsv(
                    ids, addresses, roomsCounts, areas, floors,
                    monthlyPrices, publicationDates, isRentedFlags, districtIds,
                    ref count, ref nextId, capacity, distIds, distCount,
                    replaceExisting, duplicatePolicy, currentLogin, ref hasUnsavedChanges);
            }
            else if (action == 3)
            {
                ExportDistrictsCsv(distIds, distNames, distActive, distCount);
            }
            else
            {
                if (!IsAdmin(currentRole))
                {
                    Console.WriteLine("Відмовлено в доступі: імпорт довідника районів доступний лише адміністратору.");
                    return;
                }

                Console.WriteLine("Оберіть режим імпорту довідника районів:");
                Console.WriteLine("  1 - Додати нові райони (дублікати назв пропускати)");
                Console.WriteLine("  2 - Додати нові та оновити статус існуючих районів");
                int dupMode = ReadInt("Ваш вибір (1 або 2): ", 1, 2);
                Console.WriteLine();

                ImportDistrictsCsv(
                    distIds, distNames, distActive,
                    ref distCount, ref nextDistId, distCapacity,
                    dupMode, currentLogin, ref hasUnsavedChanges);
            }
        }

        static void ExportListingsCsv(
            int[] ids, string[] addresses, int[] roomsCounts,
            double[] areas, int[] floors, double[] monthlyPrices,
            DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds,
            int count)
        {
            string path = PathTo("listings.csv");
            string[] lines = new string[count + 1];

            lines[0] = string.Join(CsvSeparator,
                "Номер",
                "Адреса",
                "Кількість кімнат",
                "Площа",
                "Поверх",
                "Ціна за місяць",
                "Дата публікації",
                "Здано",
                "Код району");

            for (int i = 0; i < count; i++)
            {
                lines[i + 1] = string.Join(CsvSeparator,
                    ids[i].ToString(CultureInfo.InvariantCulture),
                    EscapeCsv(addresses[i]),
                    roomsCounts[i].ToString(CultureInfo.InvariantCulture),
                    areas[i].ToString("F2", CultureInfo.InvariantCulture),
                    floors[i].ToString(CultureInfo.InvariantCulture),
                    monthlyPrices[i].ToString("F2", CultureInfo.InvariantCulture),
                    publicationDates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                    isRentedFlags[i] ? "1" : "0",
                    districtIds[i].ToString(CultureInfo.InvariantCulture));
            }

            try
            {
                File.WriteAllLines(path, lines, new UTF8Encoding(true));
                Console.WriteLine($"Вивантажено оголошень у CSV: {count}.");
                Console.WriteLine($"Файл: {path}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Помилка: каталог для збереження файлу не знайдено ({path}).");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Помилка: немає прав на запис у файл «{path}».");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати CSV-файл: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel або іншій програмі.");
            }
        }

        static int FindListingByCompositeKey(
            string[] addresses, int[] districtIds, int count, string address, int districtId)
        {
            for (int i = 0; i < count; i++)
            {
                if (districtIds[i] == districtId
                    && string.Equals(addresses[i], address, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }

        static void ImportListingsCsv(
            int[] ids, string[] addresses, int[] roomsCounts,
            double[] areas, int[] floors, double[] monthlyPrices,
            DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds,
            ref int count, ref int nextId, int capacity,
            int[] distIds, int distCount, bool replaceExisting, int duplicatePolicy,
            string actorLogin, ref bool hasUnsavedChanges)
        {
            string path = PathTo("listings.csv");
            string[] rawLines;

            try
            {
                rawLines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Помилка: CSV-файл не знайдено ({path}).");
                return;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Помилка: каталог із CSV-файлом не знайдено ({path}).");
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Помилка: немає прав доступу для читання файлу «{path}».");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати CSV-файл: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel або заблокований іншою програмою.");
                return;
            }

            if (replaceExisting)
            {
                if (count > 0)
                {
                    Console.Write($"Увага: усі поточні оголошення ({count} шт.) буде замінено. Продовжити? (так/ні): ");
                    string confirm = Normalize(Console.ReadLine()).ToLower();
                    if (confirm != "так")
                    {
                        Console.WriteLine("Імпорт скасовано.");
                        return;
                    }
                }

                count = 0;
                nextId = 1;
            }

            int totalRead = 0;
            int accepted = 0;
            int updated = 0;
            int duplicatesSkipped = 0;
            int rejected = 0;
            int overflowSkipped = 0;
            int maxAssignedId = nextId - 1;

            string[] rejectReasons = new string[rawLines.Length];
            int rejectLogCount = 0;

            bool checkedHeader = false;
            char sep = CsvSeparator[0];

            for (int i = 0; i < rawLines.Length; i++)
            {
                int lineNumber = i + 1;
                string line = rawLines[i].Trim('\r', '\n');

                if (line.Trim().Length == 0)
                {
                    continue;
                }

                string[] parts = SplitCsvLine(line, sep, out bool hasUnclosedQuotes);

                if (!checkedHeader)
                {
                    checkedHeader = true;
                    if (!hasUnclosedQuotes && parts.Length > 0 && !int.TryParse(Normalize(parts[0]), out _))
                    {
                        continue;
                    }
                }

                totalRead++;

                if (hasUnclosedQuotes)
                {
                    rejected++;
                    rejectReasons[rejectLogCount++] = $"рядок {lineNumber}: незакриті подвійні лапки";
                    continue;
                }

                if (parts.Length != 9)
                {
                    rejected++;
                    rejectReasons[rejectLogCount++] = $"рядок {lineNumber}: полів {parts.Length} замість 9";
                    continue;
                }

                string rawId = Normalize(parts[0]);
                if (!int.TryParse(rawId, out int parsedId) || parsedId <= 0)
                {
                    rejected++;
                    rejectReasons[rejectLogCount++] = $"рядок {lineNumber}: «{rawId}» не є додатним цілим числом (номер)";
                    continue;
                }

                string address = Normalize(parts[1]);
                if (address.Length < 3 || address.Length > 80 || !IsValidAddress(address))
                {
                    rejected++;
                    rejectReasons[rejectLogCount++] = $"рядок {lineNumber}: некоректна адреса «{address}»";
                    continue;
                }

                string rawRooms = Normalize(parts[2]);
                if (!int.TryParse(rawRooms, out int rooms) || rooms < 1 || rooms > 20)
                {
                    rejected++;
                    rejectReasons[rejectLogCount++] = $"рядок {lineNumber}: некоректна кількість кімнат «{rawRooms}»";
                    continue;
                }

                string rawArea = Normalize(parts[3]);
                if (!double.TryParse(rawArea, NumberStyles.Float, CultureInfo.InvariantCulture, out double area) || area < 10 || area > 1000)
                {
                    rejected++;
                    rejectReasons[rejectLogCount++] = $"рядок {lineNumber}: некоректна площа «{rawArea}»";
                    continue;
                }

                string rawFloor = Normalize(parts[4]);
                if (!int.TryParse(rawFloor, out int floor) || floor < 1 || floor > 100)
                {
                    rejected++;
                    rejectReasons[rejectLogCount++] = $"рядок {lineNumber}: некоректний поверх «{rawFloor}»";
                    continue;
                }

                string rawPrice = Normalize(parts[5]);
                if (!double.TryParse(rawPrice, NumberStyles.Float, CultureInfo.InvariantCulture, out double price) || price < 500 || price > 500000)
                {
                    rejected++;
                    rejectReasons[rejectLogCount++] = $"рядок {lineNumber}: некоректна ціна «{rawPrice}»";
                    continue;
                }

                string rawDate = Normalize(parts[6]);
                if (!DateTime.TryParseExact(rawDate, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime pubDate)
                    || pubDate.Year < 1900 || pubDate > DateTime.Today)
                {
                    rejected++;
                    rejectReasons[rejectLogCount++] = $"рядок {lineNumber}: дата «{rawDate}» не існує або поза допустимим діапазоном";
                    continue;
                }

                string rawRented = Normalize(parts[7]).ToLower();
                bool isRented;
                if (rawRented == "1" || rawRented == "так" || rawRented == "true")
                {
                    isRented = true;
                }
                else if (rawRented == "0" || rawRented == "ні" || rawRented == "false")
                {
                    isRented = false;
                }
                else
                {
                    rejected++;
                    rejectReasons[rejectLogCount++] = $"рядок {lineNumber}: некоректна ознака здачі «{parts[7]}»";
                    continue;
                }

                string rawDist = Normalize(parts[8]);
                if (!int.TryParse(rawDist, out int distId) || FindDistrictIndexById(distIds, distCount, distId) < 0)
                {
                    rejected++;
                    rejectReasons[rejectLogCount++] = $"рядок {lineNumber}: невідомий код району «{rawDist}»";
                    continue;
                }

                int existingIdx = FindListingByCompositeKey(addresses, districtIds, count, address, distId);
                if (existingIdx >= 0)
                {
                    if (duplicatePolicy == 2)
                    {
                        roomsCounts[existingIdx] = rooms;
                        areas[existingIdx] = area;
                        floors[existingIdx] = floor;
                        monthlyPrices[existingIdx] = price;
                        publicationDates[existingIdx] = pubDate;
                        isRentedFlags[existingIdx] = isRented;
                        updated++;
                    }
                    else
                    {
                        duplicatesSkipped++;
                    }
                    continue;
                }

                if (count >= capacity)
                {
                    overflowSkipped++;
                    continue;
                }

                int assignedId;
                if (replaceExisting && FindIndexById(ids, count, parsedId) < 0)
                {
                    assignedId = parsedId;
                }
                else
                {
                    assignedId = nextId;
                }

                ids[count] = assignedId;
                addresses[count] = address;
                roomsCounts[count] = rooms;
                areas[count] = area;
                floors[count] = floor;
                monthlyPrices[count] = price;
                publicationDates[count] = pubDate;
                isRentedFlags[count] = isRented;
                districtIds[count] = distId;

                if (assignedId > maxAssignedId)
                {
                    maxAssignedId = assignedId;
                }

                nextId = maxAssignedId + 1;
                count++;
                accepted++;
            }

            if (accepted > 0 || updated > 0 || replaceExisting)
            {
                hasUnsavedChanges = true;
            }

            string modeDescription = replaceExisting
                ? "заміна сховища"
                : (duplicatePolicy == 2 ? "додавання з оновленням дублікатів" : "додавання з пропуском дублікатів");

            Console.WriteLine();
            Console.WriteLine("=== Звіт про імпорт оголошень із CSV ===");
            Console.WriteLine($"Режим: {modeDescription}");
            Console.WriteLine($"Прочитано рядків (без заголовка): {totalRead}");
            Console.WriteLine($"Додано нових записів: {accepted}");
            Console.WriteLine($"Оновлено наявних дублікатів: {updated}");
            Console.WriteLine($"Пропущено дублікатів: {duplicatesSkipped}");
            Console.WriteLine($"Відкинуто через помилки: {rejected}");

            for (int i = 0; i < rejectLogCount; i++)
            {
                Console.WriteLine($"  {rejectReasons[i]}");
            }

            if (overflowSkipped > 0)
            {
                Console.WriteLine($"Увага (переповнення сховища на {capacity} записів): не вмістилося коректних рядків — {overflowSkipped}.");
            }

            Console.WriteLine($"Усього записів у сховищі зараз: {count} із {capacity}.");

            AppendImportLog(
                "Оголошення", "listings.csv", actorLogin, modeDescription,
                totalRead, accepted, updated, duplicatesSkipped,
                rejected, overflowSkipped, rejectReasons, rejectLogCount);
        }

        static void ExportDistrictsCsv(
            int[] distIds, string[] distNames, bool[] distActive, int distCount)
        {
            string path = PathTo("districts.csv");
            string[] lines = new string[distCount + 1];

            lines[0] = string.Join(CsvSeparator, "Код району", "Назва району", "Активний");

            for (int i = 0; i < distCount; i++)
            {
                lines[i + 1] = string.Join(CsvSeparator,
                    distIds[i].ToString(CultureInfo.InvariantCulture),
                    EscapeCsv(distNames[i]),
                    distActive[i] ? "1" : "0");
            }

            try
            {
                File.WriteAllLines(path, lines, new UTF8Encoding(true));
                Console.WriteLine($"Вивантажено районів у CSV: {distCount}.");
                Console.WriteLine($"Файл: {path}");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати districts.csv: {e.Message}");
            }
        }

        static void ImportDistrictsCsv(
            int[] distIds, string[] distNames, bool[] distActive,
            ref int distCount, ref int nextDistId, int distCapacity,
            int duplicatePolicy, string actorLogin, ref bool hasUnsavedChanges)
        {
            string path = PathTo("districts.csv");
            string[] rawLines;

            try
            {
                rawLines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Помилка: CSV-файл довідника районів не знайдено ({path}).");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати districts.csv: {e.Message}");
                return;
            }

            int totalRead = 0;
            int accepted = 0;
            int updated = 0;
            int duplicatesSkipped = 0;
            int rejected = 0;
            int overflowSkipped = 0;

            string[] rejectReasons = new string[rawLines.Length];
            int rejectLogCount = 0;
            bool checkedHeader = false;
            char sep = CsvSeparator[0];

            for (int i = 0; i < rawLines.Length; i++)
            {
                int lineNumber = i + 1;
                string line = rawLines[i].Trim('\r', '\n');
                if (line.Trim().Length == 0) continue;

                string[] parts = SplitCsvLine(line, sep, out bool hasUnclosedQuotes);

                if (!checkedHeader)
                {
                    checkedHeader = true;
                    if (!hasUnclosedQuotes && parts.Length > 0 && !int.TryParse(Normalize(parts[0]), out _))
                    {
                        continue;
                    }
                }

                totalRead++;

                if (hasUnclosedQuotes)
                {
                    rejected++;
                    rejectReasons[rejectLogCount++] = $"рядок {lineNumber}: незакриті лапки";
                    continue;
                }

                if (parts.Length != 3)
                {
                    rejected++;
                    rejectReasons[rejectLogCount++] = $"рядок {lineNumber}: полів {parts.Length} замість 3";
                    continue;
                }

                string rawId = Normalize(parts[0]);
                if (!int.TryParse(rawId, out int parsedId) || parsedId <= 0)
                {
                    rejected++;
                    rejectReasons[rejectLogCount++] = $"рядок {lineNumber}: некоректний код району «{rawId}»";
                    continue;
                }

                string name = Normalize(parts[1]);
                if (name.Length < 2 || name.Length > 40 || !IsValidLettersOnlyText(name))
                {
                    rejected++;
                    rejectReasons[rejectLogCount++] = $"рядок {lineNumber}: некоректна назва району «{name}»";
                    continue;
                }

                string rawAct = Normalize(parts[2]).ToLower();
                bool active;
                if (rawAct == "1" || rawAct == "так" || rawAct == "true") active = true;
                else if (rawAct == "0" || rawAct == "ні" || rawAct == "false") active = false;
                else
                {
                    rejected++;
                    rejectReasons[rejectLogCount++] = $"рядок {lineNumber}: некоректна ознака активності «{parts[2]}»";
                    continue;
                }

                int existingIdx = -1;
                for (int d = 0; d < distCount; d++)
                {
                    if (string.Equals(distNames[d], name, StringComparison.OrdinalIgnoreCase))
                    {
                        existingIdx = d;
                        break;
                    }
                }

                if (existingIdx >= 0)
                {
                    if (duplicatePolicy == 2)
                    {
                        distActive[existingIdx] = active;
                        updated++;
                    }
                    else
                    {
                        duplicatesSkipped++;
                    }
                    continue;
                }

                if (distCount >= distCapacity)
                {
                    overflowSkipped++;
                    continue;
                }

                int assignedId = FindDistrictIndexById(distIds, distCount, parsedId) < 0 ? parsedId : nextDistId;
                distIds[distCount] = assignedId;
                distNames[distCount] = name;
                distActive[distCount] = active;

                if (assignedId >= nextDistId) nextDistId = assignedId + 1;
                distCount++;
                accepted++;
            }

            if (accepted > 0 || updated > 0) hasUnsavedChanges = true;

            string modeDesc = duplicatePolicy == 2 ? "додавання з оновленням статусу дублікатів" : "додавання з пропуском дублікатів";

            Console.WriteLine("=== Звіт про імпорт районів із CSV ===");
            Console.WriteLine($"Прочитано рядків: {totalRead} | Додано: {accepted} | Оновлено: {updated} | Пропущено дублікатів: {duplicatesSkipped} | Відкинуто: {rejected}");
            for (int i = 0; i < rejectLogCount; i++)
            {
                Console.WriteLine($"  {rejectReasons[i]}");
            }
            if (overflowSkipped > 0)
            {
                Console.WriteLine($"Переповнення довідника ({distCapacity} записів): не вмістилося — {overflowSkipped}.");
            }

            AppendImportLog(
                "Райони", "districts.csv", actorLogin, modeDesc,
                totalRead, accepted, updated, duplicatesSkipped,
                rejected, overflowSkipped, rejectReasons, rejectLogCount);
        }

        static bool SaveDistricts(int[] distIds, string[] distNames, bool[] distActive, int distCount)
        {
            string path = PathTo("districts.txt");
            string[] lines = new string[distCount];

            for (int i = 0; i < distCount; i++)
            {
                string safeName = distNames[i].Replace(";", ",");
                lines[i] = distIds[i] + ";" + safeName + ";" + (distActive[i] ? "1" : "0");
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено районів: {distCount} ({path}).");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти довідник районів: {e.Message}");
                return false;
            }
        }

        static bool LoadDistricts(
            int[] distIds, string[] distNames, bool[] distActive,
            ref int distCount, ref int nextDistId, int capacity)
        {
            string path = PathTo("districts.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл районів (districts.txt) не знайдено.");
                distCount = 0;
                return false;
            }

            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                distCount = 0;
                int maxId = 0;

                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim().Length == 0) continue;
                    if (distCount == capacity) break;

                    string[] parts = lines[i].Split(';');
                    if (parts.Length != 3) continue;

                    if (!int.TryParse(parts[0], out int id)) continue;
                    string name = Normalize(parts[1]);
                    if (name.Length < 2) continue;
                    bool active = (parts[2] == "1" || string.Equals(parts[2], "true", StringComparison.OrdinalIgnoreCase));

                    distIds[distCount] = id;
                    distNames[distCount] = name;
                    distActive[distCount] = active;

                    if (id > maxId) maxId = id;
                    distCount++;
                }

                nextDistId = maxId + 1;
                Console.WriteLine($"Завантажено районів: {distCount}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл районів: {e.Message}");
                return false;
            }
        }

        static bool SaveUsers(
            int[] userIds, string[] logins, int[] hashes, string[] fullNames,
            string[] roles, bool[] userActive, int userCount)
        {
            string path = PathTo("users.txt");
            string[] lines = new string[userCount];

            for (int i = 0; i < userCount; i++)
            {
                string safeLogin = logins[i].Replace(";", "_");
                string safeFullName = fullNames[i].Replace(";", ",");
                string safeRole = roles[i].Replace(";", "_");

                lines[i] = userIds[i] + ";"
                    + safeLogin + ";"
                    + hashes[i] + ";"
                    + safeFullName + ";"
                    + safeRole + ";"
                    + (userActive[i] ? "1" : "0");
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено користувачів: {userCount} ({path}).");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти користувачів: {e.Message}");
                return false;
            }
        }

        static bool LoadUsers(
            int[] userIds, string[] logins, int[] hashes, string[] fullNames,
            string[] roles, bool[] userActive,
            ref int userCount, ref int nextUserId, int capacity)
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл користувачів (users.txt) не знайдено.");
                userCount = 0;
                return false;
            }

            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                userCount = 0;
                int maxId = 0;

                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim().Length == 0) continue;
                    if (userCount == capacity) break;

                    string[] parts = lines[i].Split(';');
                    if (parts.Length != 6) continue;

                    if (!int.TryParse(parts[0], out int id)) continue;
                    string login = Normalize(parts[1]);
                    if (login.Length < 3) continue;
                    if (!int.TryParse(parts[2], out int hash)) continue;
                    string fullName = Normalize(parts[3]);
                    string role = Normalize(parts[4]);
                    bool active = (parts[5] == "1" || string.Equals(parts[5], "true", StringComparison.OrdinalIgnoreCase));

                    userIds[userCount] = id;
                    logins[userCount] = login;
                    hashes[userCount] = hash;
                    fullNames[userCount] = fullName;
                    roles[userCount] = role;
                    userActive[userCount] = active;

                    if (id > maxId) maxId = id;
                    userCount++;
                }

                nextUserId = maxId + 1;
                Console.WriteLine($"Завантажено користувачів: {userCount}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл користувачів: {e.Message}");
                return false;
            }
        }

        static bool SaveListings(
            int[] ids, string[] addresses, int[] roomsCounts,
            double[] areas, int[] floors, double[] monthlyPrices,
            DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds,
            int count)
        {
            string path = PathTo("listings.txt");
            string[] lines = new string[count];

            for (int i = 0; i < count; i++)
            {
                string safeAddress = addresses[i].Replace(";", ",");
                lines[i] = ids[i] + ";"
                    + safeAddress + ";"
                    + roomsCounts[i] + ";"
                    + areas[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + floors[i] + ";"
                    + monthlyPrices[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + publicationDates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + ";"
                    + (isRentedFlags[i] ? "1" : "0") + ";"
                    + districtIds[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено оголошень: {count} ({path}).");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти оголошення: {e.Message}");
                return false;
            }
        }

        static bool LoadListings(
            int[] ids, string[] addresses, int[] roomsCounts,
            double[] areas, int[] floors, double[] monthlyPrices,
            DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds,
            ref int count, ref int nextId, int capacity)
        {
            string path = PathTo("listings.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл оголошень (listings.txt) не знайдено, починаємо з порожнього сховища.");
                count = 0;
                return false;
            }

            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                count = 0;
                int maxId = 0;

                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim().Length == 0) continue;
                    if (count == capacity) break;

                    string[] parts = lines[i].Split(';');
                    if (parts.Length != 9) continue;

                    if (!int.TryParse(parts[0], out int id)) continue;
                    string address = Normalize(parts[1]);
                    if (!int.TryParse(parts[2], out int rooms)) continue;
                    if (!double.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double area)) continue;
                    if (!int.TryParse(parts[4], out int floor)) continue;
                    if (!double.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double price)) continue;
                    if (!DateTime.TryParseExact(parts[6], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime pubDate)) continue;
                    bool isRented = (parts[7] == "1" || string.Equals(parts[7], "true", StringComparison.OrdinalIgnoreCase));
                    if (!int.TryParse(parts[8], out int distId)) continue;

                    ids[count] = id;
                    addresses[count] = address;
                    roomsCounts[count] = rooms;
                    areas[count] = area;
                    floors[count] = floor;
                    monthlyPrices[count] = price;
                    publicationDates[count] = pubDate;
                    isRentedFlags[count] = isRented;
                    districtIds[count] = distId;

                    if (id > maxId) maxId = id;
                    count++;
                }

                nextId = maxId + 1;
                Console.WriteLine($"Завантажено оголошень: {count}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл оголошень: {e.Message}");
                return false;
            }
        }

        static void SaveAllData(
            int[] ids, string[] addresses, int[] roomsCounts, double[] areas, int[] floors,
            double[] monthlyPrices, DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds, int count,
            int[] distIds, string[] distNames, bool[] distActive, int distCount,
            int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, int userCount,
            ref bool hasUnsavedChanges)
        {
            Console.WriteLine("=== Збереження всіх даних у файли ===");
            bool okDist = SaveDistricts(distIds, distNames, distActive, distCount);
            bool okUsers = SaveUsers(userIds, logins, hashes, fullNames, roles, userActive, userCount);
            bool okListings = SaveListings(
                ids, addresses, roomsCounts, areas, floors,
                monthlyPrices, publicationDates, isRentedFlags, districtIds, count);

            if (okDist && okUsers && okListings)
            {
                hasUnsavedChanges = false;
                Console.WriteLine("Усі три сутності успішно збережено.");
            }
            else
            {
                Console.WriteLine("Увага: під час збереження виникли помилки.");
            }
        }

        static void LoadAllData(
            int[] ids, string[] addresses, int[] roomsCounts, double[] areas, int[] floors,
            double[] monthlyPrices, DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds,
            ref int count, ref int nextId, int capacity,
            int[] distIds, string[] distNames, bool[] distActive, ref int distCount, ref int nextDistId, int distCapacity,
            int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive,
            ref int userCount, ref int nextUserId, int userCapacity,
            ref bool hasUnsavedChanges, bool isStartup)
        {
            if (!isStartup)
            {
                Console.WriteLine("=== Завантаження всіх даних із файлів ===");
            }

            bool distLoaded = LoadDistricts(distIds, distNames, distActive, ref distCount, ref nextDistId, distCapacity);
            if (!distLoaded && distCount == 0)
            {
                SeedDefaultDistricts(distIds, distNames, distActive, ref distCount, ref nextDistId, distCapacity);
                Console.WriteLine("Створено початковий довідник районів.");
            }

            bool usersLoaded = LoadUsers(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId, userCapacity);
            if (!usersLoaded || userCount == 0)
            {
                EnsureDefaultAdmin(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId, userCapacity);
                Console.WriteLine("Створено обліковий запис адміністратора за замовчуванням (admin / admin123).");
            }

            LoadListings(
                ids, addresses, roomsCounts, areas, floors,
                monthlyPrices, publicationDates, isRentedFlags, districtIds,
                ref count, ref nextId, capacity);

            hasUnsavedChanges = false;
        }

        static void HandleReloadFromFiles(
            int[] ids, string[] addresses, int[] roomsCounts, double[] areas, int[] floors,
            double[] monthlyPrices, DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds,
            ref int count, ref int nextId, int capacity,
            int[] distIds, string[] distNames, bool[] distActive, ref int distCount, ref int nextDistId, int distCapacity,
            int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive,
            ref int userCount, ref int nextUserId, int userCapacity,
            ref bool hasUnsavedChanges, string currentRole)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Відмовлено в доступі: перезавантаження файлів доступне лише адміністратору.");
                return;
            }

            if (hasUnsavedChanges)
            {
                Console.Write("Увага: є незбережені зміни, які буде втрачено. Продовжити завантаження? (так/ні): ");
                string confirm = Normalize(Console.ReadLine()).ToLower();
                if (confirm != "так")
                {
                    Console.WriteLine("Завантаження скасовано.");
                    return;
                }
            }

            LoadAllData(
                ids, addresses, roomsCounts, areas, floors, monthlyPrices,
                publicationDates, isRentedFlags, districtIds, ref count, ref nextId, capacity,
                distIds, distNames, distActive, ref distCount, ref nextDistId, distCapacity,
                userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId, userCapacity,
                ref hasUnsavedChanges, isStartup: false);
        }

        static bool ConfirmExitWithSave(
            int[] ids, string[] addresses, int[] roomsCounts, double[] areas, int[] floors,
            double[] monthlyPrices, DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds, int count,
            int[] distIds, string[] distNames, bool[] distActive, int distCount,
            int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, int userCount,
            ref bool hasUnsavedChanges)
        {
            if (!hasUnsavedChanges)
            {
                return true;
            }

            Console.WriteLine("У вас є незбережені зміни у даних.");
            Console.Write("Зберегти зміни перед виходом? (так / ні / скасувати): ");
            string answer = Normalize(Console.ReadLine()).ToLower();

            if (answer == "так")
            {
                SaveAllData(
                    ids, addresses, roomsCounts, areas, floors, monthlyPrices,
                    publicationDates, isRentedFlags, districtIds, count,
                    distIds, distNames, distActive, distCount,
                    userIds, logins, hashes, fullNames, roles, userActive, userCount,
                    ref hasUnsavedChanges);
                return true;
            }

            if (answer == "ні")
            {
                Console.WriteLine("Вихід без збереження змін.");
                return true;
            }

            Console.WriteLine("Вихід скасовано.");
            return false;
        }

        static bool IsAdmin(string role)
        {
            return string.Equals(role, "адміністратор", StringComparison.OrdinalIgnoreCase);
        }

        static void EnsureDefaultAdmin(
            int[] userIds, string[] logins, int[] hashes, string[] fullNames,
            string[] roles, bool[] userActive,
            ref int userCount, ref int nextUserId, int capacity)
        {
            if (userCount == 0 && capacity > 0)
            {
                userIds[0] = nextUserId;
                logins[0] = "admin";
                hashes[0] = PasswordHash("admin123");
                fullNames[0] = "Адміністратор Системи";
                roles[0] = "адміністратор";
                userActive[0] = true;

                userCount = 1;
                nextUserId++;
            }
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }

                if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
        }

        static int AuthenticateUser(
            int[] userIds, string[] logins, int[] hashes, string[] fullNames,
            string[] roles, bool[] userActive,
            ref int userCount, ref int nextUserId, int userCapacity,
            ref bool hasUnsavedChanges)
        {
            while (true)
            {
                Console.WriteLine("=== Вхід до системи «Оренда житла» ===");
                Console.WriteLine("1 - Увійти");
                Console.WriteLine("2 - Зареєструватися");
                Console.WriteLine("3 - Дослід із кодами символів та UTF-8");
                Console.WriteLine("0 - Вихід із програми");
                Console.Write("Ваш вибір: ");
                string choice = Normalize(Console.ReadLine());
                Console.WriteLine();

                if (choice == "1")
                {
                    int idx = Login(logins, hashes, userActive, userCount);
                    if (idx >= 0)
                    {
                        Console.WriteLine($"\nВітаємо, {fullNames[idx]} ({roles[idx]})!");
                        Pause();
                        return idx;
                    }
                    Pause();
                }
                else if (choice == "2")
                {
                    Register(
                        userIds, logins, hashes, fullNames, roles, userActive,
                        ref userCount, ref nextUserId, userCapacity, ref hasUnsavedChanges);
                    Pause();
                }
                else if (choice == "3")
                {
                    RunEncodingExperiment();
                    Pause();
                }
                else if (choice == "0")
                {
                    return -1;
                }
                else
                {
                    ShowInvalidChoice();
                    Pause();
                }
            }
        }

        static bool IsValidLogin(string login)
        {
            if (login == null || login.Length < 3 || login.Length > 20)
            {
                return false;
            }

            for (int i = 0; i < login.Length; i++)
            {
                char c = login[i];
                bool isAsciiLetter = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
                bool isDigit = c >= '0' && c <= '9';
                if (!isAsciiLetter && !isDigit && c != '_' && c != '-')
                {
                    return false;
                }
            }
            return true;
        }

        static bool Register(
            int[] userIds, string[] logins, int[] hashes, string[] fullNames,
            string[] roles, bool[] userActive,
            ref int userCount, ref int nextUserId, int userCapacity,
            ref bool hasUnsavedChanges)
        {
            if (userCount == userCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }

            string login = ReadText("Логін (3 - 20 символів, латиниця/цифри): ", 3, 20);
            if (!IsValidLogin(login))
            {
                Console.WriteLine("Помилка: логін може містити лише латинські літери, цифри, '-' або '_'.");
                return false;
            }

            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Помилка: такий логін уже зайнятий.");
                    return false;
                }
            }

            string password = ReadPassword("Пароль (щонайменше 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Помилка: пароль закороткий (потрібно щонайменше 4 символи).");
                return false;
            }

            string fullName = ReadPersonName("Прізвище та ім'я: ", 2, 40);

            userIds[userCount] = nextUserId;
            logins[userCount] = login;
            hashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач";
            userActive[userCount] = true;

            userCount++;
            nextUserId++;
            hasUnsavedChanges = true;

            Console.WriteLine($"Користувача «{login}» створено з роллю «користувач». Тепер ви можете увійти.");
            return true;
        }

        static int Login(string[] logins, int[] hashes, bool[] userActive, int userCount)
        {
            Console.Write("Логін: ");
            string login = Normalize(Console.ReadLine());
            string password = ReadPassword("Пароль: ");

            if (login.Length == 0 || password.Length == 0)
            {
                Console.WriteLine("Неправильний логін або пароль.");
                return -1;
            }

            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)
                    && hashes[i] == hash
                    && userActive[i])
                {
                    return i;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static void ChangePassword(int[] hashes, int currentUserIndex, ref bool hasUnsavedChanges)
        {
            Console.WriteLine("=== Зміна пароля ===");
            string currentPassword = ReadPassword("Введіть поточний пароль: ");

            if (PasswordHash(currentPassword) != hashes[currentUserIndex])
            {
                Console.WriteLine("Помилка: поточний пароль введено неправильно.");
                return;
            }

            string newPassword1 = ReadPassword("Введіть новий пароль (щонайменше 4 символи): ");
            if (newPassword1.Length < 4)
            {
                Console.WriteLine("Помилка: новий пароль закороткий.");
                return;
            }

            string newPassword2 = ReadPassword("Повторіть новий пароль: ");
            if (newPassword1 != newPassword2)
            {
                Console.WriteLine("Помилка: введені нові паролі не збігаються.");
                return;
            }

            hashes[currentUserIndex] = PasswordHash(newPassword1);
            hasUnsavedChanges = true;
            Console.WriteLine("Пароль успішно змінено.");
        }

        static void ShowRoleMenu(string login, string fullName, string role, bool hasUnsavedChanges)
        {
            string dirtyMark = hasUnsavedChanges ? " [є незбережені зміни]" : "";
            Console.WriteLine($"=== Оренда житла | {fullName} ({login}) | Роль: {role}{dirtyMark} ===");
            Console.WriteLine("1 - Показати всі оголошення");
            Console.WriteLine("3 - Знайти за умовою (текст у полях / діапазон ціни)");
            Console.WriteLine("6 - Зведена таблиця (райони / кількість кімнат)");
            Console.WriteLine("7 - Зберегти всі дані у файли");
            Console.WriteLine("9 - Експорт / імпорт CSV");
            Console.WriteLine("11 - Довідка про систему та сутність");
            Console.WriteLine("12 - Підсумки по оголошеннях");
            Console.WriteLine("14 - Дослід із кодами символів та обсягом у UTF-8");
            Console.WriteLine("15 - Змінити пароль");

            if (IsAdmin(role))
            {
                Console.WriteLine("--- Дії адміністратора ---");
                Console.WriteLine("2 - Додати оголошення");
                Console.WriteLine("4 - Змінити оголошення");
                Console.WriteLine("5 - Видалити оголошення");
                Console.WriteLine("8 - Завантажити дані з файлів");
                Console.WriteLine("10 - Заповнити тестовими оголошеннями");
                Console.WriteLine("13 - Довідник районів (перегляд / додавання / вимкнення)");
            }

            Console.WriteLine("99 - Вийти з облікового запису");
            Console.WriteLine("0 - Вихід із програми");
            Console.Write("Ваш вибір: ");
        }

        static void RunEncodingExperiment()
        {
            Console.WriteLine("=== Дослід із кодами символів та обсягом тексту в UTF-8 ===");
            Console.Write("Введіть рядок для аналізу (латиниця, кирилиця, емодзі): ");
            string input = Console.ReadLine();

            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Рядок порожній.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"Символ",-12} {"Код (Unicode)",15} {"Байт у UTF-8",14}");
            Console.WriteLine(new string('-', 43));

            for (int i = 0; i < input.Length; i++)
            {
                if (char.IsHighSurrogate(input[i]) && i + 1 < input.Length && char.IsLowSurrogate(input[i + 1]))
                {
                    string emoji = input.Substring(i, 2);
                    int codePoint = char.ConvertToUtf32(input[i], input[i + 1]);
                    int bytesCount = Encoding.UTF8.GetByteCount(emoji);
                    Console.WriteLine($"{emoji,-12} {codePoint,15} {bytesCount,14}");
                    i++;
                }
                else
                {
                    char c = input[i];
                    int code = (int)c;
                    int bytesCount = Encoding.UTF8.GetByteCount(new char[] { c });
                    string displayChar = c == ' ' ? "' ' (пробіл)" : c.ToString();
                    Console.WriteLine($"{displayChar,-12} {code,15} {bytesCount,14}");
                }
            }

            Console.WriteLine(new string('-', 43));
            int totalBytes = Encoding.UTF8.GetByteCount(input);
            int textElements = new StringInfo(input).LengthInTextElements;
            Console.WriteLine($"Довжина властивістю Length (char): {input.Length}");
            Console.WriteLine($"Кількість видимих символів: {textElements}");
            Console.WriteLine($"Підсумковий обсяг у UTF-8: {totalBytes} байт(ів).");
        }

        static void ShowGoodbye()
        {
            Console.WriteLine("Роботу завершено. До побачення!");
        }

        static void ShowInvalidChoice()
        {
            Console.WriteLine("Помилка: такого пункту меню не існує. Спробуйте ще раз.");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static string Normalize(string input)
        {
            if (input == null)
            {
                return "";
            }

            string result = input.Trim();
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }
            return result;
        }

        static string Fit(string value, int width)
        {
            if (value == null)
            {
                value = "";
            }

            if (value.Length <= width)
            {
                return value.PadRight(width);
            }

            return value.Substring(0, width - 1) + "…";
        }

        static bool IsValidLettersOnlyText(string value)
        {
            if (value == null || value.Length < 2)
            {
                return false;
            }

            int letterCount = 0;

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    letterCount++;
                }
                else if (c != ' ' && c != '-' && c != '\'' && c != '’')
                {
                    return false;
                }
            }

            return letterCount >= 2;
        }

        static bool IsValidAddress(string value)
        {
            if (value == null || value.Length < 3)
            {
                return false;
            }

            int letterCount = 0;

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    letterCount++;
                }
                else if (!char.IsDigit(c) && c != ' ' && c != '.' && c != ',' && c != ';' && c != '-' && c != '/' && c != '\'' && c != '’' && c != '"')
                {
                    return false;
                }
            }

            return letterCount >= 2;
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Помилка: потрібне ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());

                if (double.TryParse(input, out double value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Помилка: потрібне число від {min} до {max}.");
            }
        }

        static string ReadText(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());

                if (value.Length < minLength)
                {
                    Console.WriteLine($"Помилка: рядок не може бути коротшим за {minLength} символи.");
                    continue;
                }

                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: рядок не може перевищувати {maxLength} символів.");
                    continue;
                }

                return value;
            }
        }

        static string ReadAddress(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                string value = ReadText(prompt, minLength, maxLength);
                if (IsValidAddress(value))
                {
                    return value;
                }

                Console.WriteLine("Помилка: адреса має містити щонайменше 2 літери і лише дозволені символи.");
            }
        }

        static string ReadDistrictName(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                string value = ReadText(prompt, minLength, maxLength);
                if (IsValidLettersOnlyText(value))
                {
                    return value;
                }

                Console.WriteLine("Помилка: назва району має містити щонайменше 2 літери (дозволені лише літери, пробіли, дефіси та апострофи).");
            }
        }

        static string ReadPersonName(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                string value = ReadText(prompt, minLength, maxLength);
                if (IsValidLettersOnlyText(value))
                {
                    return value;
                }

                Console.WriteLine("Помилка: прізвище та ім'я мають містити щонайменше 2 літери (дозволені лише літери, пробіли, дефіси та апострофи).");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());

                if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    if (date.Year >= 1900 && date <= DateTime.Today)
                    {
                        return date;
                    }
                    Console.WriteLine("Помилка: дата має бути від 01.01.1900 і не в майбутньому.");
                    continue;
                }

                Console.WriteLine("Помилка: введіть коректну дату у форматі дд.мм.рррр.");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string normalized = Normalize(Console.ReadLine()).ToLower();

                if (normalized == "так") return true;
                if (normalized == "ні") return false;

                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static void SeedDefaultDistricts(
            int[] distIds, string[] distNames, bool[] distActive,
            ref int distCount, ref int nextDistId, int capacity)
        {
            string[] initialDistricts = { "Центральний", "Приморський", "Київський", "Малиновський" };

            for (int i = 0; i < initialDistricts.Length; i++)
            {
                if (distCount == capacity) break;

                distIds[distCount] = nextDistId;
                distNames[distCount] = Normalize(initialDistricts[i]);
                distActive[distCount] = true;

                distCount++;
                nextDistId++;
            }
        }

        static int FindDistrictIndexById(int[] distIds, int distCount, int id)
        {
            for (int i = 0; i < distCount; i++)
            {
                if (distIds[i] == id) return i;
            }
            return -1;
        }

        static string GetDistrictName(int[] distIds, string[] distNames, int distCount, int id)
        {
            int index = FindDistrictIndexById(distIds, distCount, id);
            return index >= 0 ? distNames[index] : "(невідомий)";
        }

        static bool HasActiveDistricts(bool[] distActive, int distCount)
        {
            for (int i = 0; i < distCount; i++)
            {
                if (distActive[i]) return true;
            }
            return false;
        }

        static int SelectActiveDistrictId(
            int[] distIds, string[] distNames, bool[] distActive, int distCount)
        {
            Console.WriteLine("Доступні активні райони:");
            for (int i = 0; i < distCount; i++)
            {
                if (distActive[i]) Console.WriteLine($"  {distIds[i]} - {distNames[i]}");
            }

            while (true)
            {
                int selectedId = ReadInt("Оберіть код району зі списку: ", 1, int.MaxValue);
                int idx = FindDistrictIndexById(distIds, distCount, selectedId);

                if (idx >= 0 && distActive[idx]) return selectedId;

                Console.WriteLine("Помилка: вказаний район не існує або вимкнений.");
            }
        }

        static void HandleDistrictsMenu(
            int[] distIds, string[] distNames, bool[] distActive,
            ref int distCount, ref int nextDistId, int capacity,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Відмовлено в доступі: керування довідником районів доступне лише адміністратору.");
                return;
            }

            Console.WriteLine("=== Довідник районів ===");
            Console.WriteLine("  1 - Показати всі райони");
            Console.WriteLine("  2 - Додати новий район");
            Console.WriteLine("  3 - Вимкнути район");
            int action = ReadInt("Ваш вибір (1 - 3): ", 1, 3);
            Console.WriteLine();

            if (action == 1)
            {
                PrintAllDistricts(distIds, distNames, distActive, distCount);
            }
            else if (action == 2)
            {
                AddDistrict(distIds, distNames, distActive, ref distCount, ref nextDistId, capacity, currentRole, ref hasUnsavedChanges);
            }
            else
            {
                DeactivateDistrict(distIds, distNames, distActive, distCount, currentRole, ref hasUnsavedChanges);
            }
        }

        static void PrintAllDistricts(int[] distIds, string[] distNames, bool[] distActive, int distCount)
        {
            if (distCount == 0)
            {
                Console.WriteLine("Довідник районів порожній.");
                return;
            }

            Console.WriteLine($"{"Код",4} {"Назва району",-22} {"Статус",10}");
            Console.WriteLine(new string('-', 38));

            for (int i = 0; i < distCount; i++)
            {
                string status = distActive[i] ? "активний" : "вимкнено";
                Console.WriteLine($"{distIds[i],4} {Fit(distNames[i], 22)} {status,10}");
            }
        }

        static void AddDistrict(
            int[] distIds, string[] distNames, bool[] distActive,
            ref int distCount, ref int nextDistId, int capacity,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Відмовлено в доступі: додавання району доступне лише адміністратору.");
                return;
            }

            if (distCount == capacity)
            {
                Console.WriteLine("Довідник районів заповнений.");
                return;
            }

            string name = ReadDistrictName("Назва нового району: ", 2, 40);

            for (int i = 0; i < distCount; i++)
            {
                if (string.Equals(distNames[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Помилка: район «{distNames[i]}» вже існує у довіднику.");
                    return;
                }
            }

            distIds[distCount] = nextDistId;
            distNames[distCount] = name;
            distActive[distCount] = true;

            distCount++;
            nextDistId++;
            hasUnsavedChanges = true;

            Console.WriteLine($"Додано район №{distIds[distCount - 1]} «{name}».");
        }

        static void DeactivateDistrict(
            int[] distIds, string[] distNames, bool[] distActive, int distCount,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Відмовлено в доступі: вимкнення району доступне лише адміністратору.");
                return;
            }

            if (distCount == 0)
            {
                Console.WriteLine("Довідник районів порожній.");
                return;
            }

            PrintAllDistricts(distIds, distNames, distActive, distCount);
            Console.WriteLine();

            int id = ReadInt("Введіть код району для вимкнення: ", 1, int.MaxValue);
            int index = FindDistrictIndexById(distIds, distCount, id);

            if (index == -1)
            {
                Console.WriteLine($"Району з кодом №{id} не існує.");
                return;
            }

            if (!distActive[index])
            {
                Console.WriteLine($"Район №{id} («{distNames[index]}») вже вимкнено.");
                return;
            }

            distActive[index] = false;
            hasUnsavedChanges = true;
            Console.WriteLine($"Район №{id} («{distNames[index]}») вимкнено.");
        }

        static double[,] BuildPivotGrid(
            int[] districtIds, int[] roomsCounts, double[] monthlyPrices, int count,
            int[] distIds, int distCount, int maxRoomsColumns, bool sumByMonthlyPrice)
        {
            double[,] grid = new double[distCount, maxRoomsColumns];

            for (int k = 0; k < count; k++)
            {
                int row = FindDistrictIndexById(distIds, distCount, districtIds[k]);
                int col = roomsCounts[k] >= maxRoomsColumns ? maxRoomsColumns - 1 : roomsCounts[k] - 1;

                if (row >= 0 && col >= 0)
                {
                    grid[row, col] += sumByMonthlyPrice ? monthlyPrices[k] : 1;
                }
            }

            return grid;
        }

        static void PrintPivotGrid(double[,] grid, string[] distNames, bool sumByMonthlyPrice)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);

            string title = sumByMonthlyPrice
                ? "Зведена таблиця: сумарна місячна вартість оренди (грн) за районами та кімнатами:"
                : "Зведена таблиця: кількість оголошень за районами та кімнатами:";
            Console.WriteLine(title);
            Console.WriteLine();

            Console.Write($"{"Район \\ Кімнати",-22}");
            for (int j = 0; j < cols; j++)
            {
                string colHeader = (j == cols - 1) ? $"{j + 1}+ кімн." : $"{j + 1} кімн.";
                Console.Write($"{colHeader,12}");
            }
            Console.WriteLine($"{"Разом",14}");

            int lineWidth = 22 + cols * 12 + 14;
            Console.WriteLine(new string('-', lineWidth));

            double[] colTotals = new double[cols];
            double grandTotalFromRows = 0;

            for (int i = 0; i < rows; i++)
            {
                Console.Write($"{Fit(distNames[i], 22)}");
                double rowTotal = 0;

                for (int j = 0; j < cols; j++)
                {
                    double val = grid[i, j];
                    rowTotal += val;
                    colTotals[j] += val;
                    Console.Write($"{val,12:F0}");
                }

                grandTotalFromRows += rowTotal;
                Console.WriteLine($"{rowTotal,14:F0}");
            }

            Console.WriteLine(new string('-', lineWidth));

            Console.Write($"{"Разом по стовп.",-22}");
            double grandTotalFromCols = 0;

            for (int j = 0; j < cols; j++)
            {
                grandTotalFromCols += colTotals[j];
                Console.Write($"{colTotals[j],12:F0}");
            }
            Console.WriteLine($"{grandTotalFromRows,14:F0}");

            Console.WriteLine($"\nКонтрольна перевірка підсумків: по рядках = {grandTotalFromRows:F0}, по стовпцях = {grandTotalFromCols:F0} (збігаються).");
        }

        static void HandlePivotTableMenu(
            int[] districtIds, int[] roomsCounts, double[] monthlyPrices, int count,
            int[] distIds, string[] distNames, int distCount)
        {
            if (distCount == 0)
            {
                Console.WriteLine("Довідник районів порожній.");
                return;
            }

            if (count == 0)
            {
                Console.WriteLine("Сховище оголошень порожнє.");
                return;
            }

            Console.WriteLine("Оберіть показник для комірок зведеної таблиці:");
            Console.WriteLine("  1 - Кількість оголошень");
            Console.WriteLine("  2 - Сума місячної ціни оренди (грн)");
            int mode = ReadInt("Ваш вибір (1 або 2): ", 1, 2);
            Console.WriteLine();

            const int MaxRoomsColumns = 4;
            bool sumByPrice = (mode == 2);

            double[,] grid = BuildPivotGrid(
                districtIds, roomsCounts, monthlyPrices, count,
                distIds, distCount, MaxRoomsColumns, sumByPrice);

            PrintPivotGrid(grid, distNames, sumByPrice);
        }

        static void CalculateSummarySinglePass(
            int[] ids, double[] monthlyPrices, double[] areas, int[] districtIds, int count,
            out double avgPricePerSqm, out double maxPrice, out int maxPriceId,
            out double minPrice, out int minPriceId, out double avgMonthlyPrice)
        {
            if (count <= 0)
            {
                avgPricePerSqm = 0;
                maxPrice = 0;
                maxPriceId = 0;
                minPrice = 0;
                minPriceId = 0;
                avgMonthlyPrice = 0;
                return;
            }

            double sumPrices = monthlyPrices[0];
            double sumPricePerSqm = areas[0] > 0 ? monthlyPrices[0] / areas[0] : 0;
            int validAreaCount = areas[0] > 0 ? 1 : 0;

            maxPrice = monthlyPrices[0];
            maxPriceId = ids[0];
            minPrice = monthlyPrices[0];
            minPriceId = ids[0];

            for (int i = 1; i < count; i++)
            {
                double currentPrice = monthlyPrices[i];
                sumPrices += currentPrice;

                if (areas[i] > 0)
                {
                    sumPricePerSqm += currentPrice / areas[i];
                    validAreaCount++;
                }

                if (currentPrice > maxPrice)
                {
                    maxPrice = currentPrice;
                    maxPriceId = ids[i];
                }

                if (currentPrice < minPrice)
                {
                    minPrice = currentPrice;
                    minPriceId = ids[i];
                }
            }

            avgMonthlyPrice = sumPrices / count;
            avgPricePerSqm = validAreaCount > 0 ? sumPricePerSqm / validAreaCount : 0;
        }

        static void ShowSummary(int[] ids, double[] monthlyPrices, double[] areas, int[] districtIds, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає даних для підрахунку підсумків.");
                return;
            }

            CalculateSummarySinglePass(
                ids, monthlyPrices, areas, districtIds, count,
                out double avgPricePerSqm, out double maxPrice, out int maxPriceId,
                out double minPrice, out int minPriceId, out double avgMonthlyPrice);

            Console.WriteLine("=== Підсумки по оголошеннях ===");
            Console.WriteLine($"  Кількість записів: {count}");
            Console.WriteLine($"  Середня ціна за 1 м²: {avgPricePerSqm:F2} грн/м²");
            Console.WriteLine($"  Найбільша місячна ціна: {maxPrice:F2} грн (оголошення №{maxPriceId})");
            Console.WriteLine($"  Найменша місячна ціна: {minPrice:F2} грн (оголошення №{minPriceId})");
            Console.WriteLine($"  Середня місячна ціна оренди: {avgMonthlyPrice:F2} грн");
        }

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id) return i;
            }
            return -1;
        }

        static void DeleteListing(
            int[] ids, string[] addresses, int[] roomsCounts,
            double[] areas, int[] floors, double[] monthlyPrices,
            DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds,
            ref int count, string currentRole, ref bool hasUnsavedChanges)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Відмовлено в доступі: видалення оголошень доступне лише адміністратору.");
                return;
            }

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Видаляти нічого.");
                return;
            }

            int id = ReadInt("Введіть номер оголошення для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Оголошення №{id} немає.");
                return;
            }

            Console.Write($"Справді видалити оголошення №{id} ({addresses[index]})? (так/ні): ");
            string confirm = Normalize(Console.ReadLine()).ToLower();
            if (confirm != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                addresses[i] = addresses[i + 1];
                roomsCounts[i] = roomsCounts[i + 1];
                areas[i] = areas[i + 1];
                floors[i] = floors[i + 1];
                monthlyPrices[i] = monthlyPrices[i + 1];
                publicationDates[i] = publicationDates[i + 1];
                isRentedFlags[i] = isRentedFlags[i + 1];
                districtIds[i] = districtIds[i + 1];
            }

            count--;
            hasUnsavedChanges = true;
            Console.WriteLine($"Оголошення №{id} видалено. Лишилося записів: {count}.");
        }

        static void EditListing(
            int[] ids, string[] addresses, int[] roomsCounts,
            double[] areas, int[] floors, double[] monthlyPrices,
            DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds,
            int count, int[] distIds, string[] distNames, bool[] distActive, int distCount,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Відмовлено в доступі: редагування оголошень доступне лише адміністратору.");
                return;
            }

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Редагувати нічого.");
                return;
            }

            int id = ReadInt("Введіть номер оголошення для редагування: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Оголошення №{id} не знайдено.");
                return;
            }

            bool changed = false;
            Console.WriteLine($"\nРедагування оголошення №{ids[index]} (натисніть Enter, щоб залишити поле без змін):");

            while (true)
            {
                Console.Write($"Адреса [{addresses[index]}]: ");
                string normalizedAddress = Normalize(Console.ReadLine());
                if (normalizedAddress.Length == 0) break;
                if (normalizedAddress.Length >= 3 && normalizedAddress.Length <= 80 && IsValidAddress(normalizedAddress))
                {
                    addresses[index] = normalizedAddress;
                    changed = true;
                    break;
                }
                Console.WriteLine("Помилка: введіть коректну адресу (3 - 80 символів) або порожній Enter.");
            }

            while (true)
            {
                Console.Write($"Кількість кімнат [{roomsCounts[index]}]: ");
                string roomsInput = Normalize(Console.ReadLine());
                if (roomsInput.Length == 0) break;
                if (int.TryParse(roomsInput, out int newRooms) && newRooms >= 1 && newRooms <= 20)
                {
                    roomsCounts[index] = newRooms;
                    changed = true;
                    break;
                }
                Console.WriteLine("Помилка: потрібне ціле число від 1 до 20 або порожній Enter.");
            }

            while (true)
            {
                Console.Write($"Площа, м² [{areas[index]:F1}]: ");
                string areaInput = Normalize(Console.ReadLine());
                if (areaInput.Length == 0) break;
                if (double.TryParse(areaInput, out double newArea) && newArea >= 10 && newArea <= 1000)
                {
                    areas[index] = newArea;
                    changed = true;
                    break;
                }
                Console.WriteLine("Помилка: потрібне число від 10 до 1000 або порожній Enter.");
            }

            while (true)
            {
                Console.Write($"Поверх [{floors[index]}]: ");
                string floorInput = Normalize(Console.ReadLine());
                if (floorInput.Length == 0) break;
                if (int.TryParse(floorInput, out int newFloor) && newFloor >= 1 && newFloor <= 100)
                {
                    floors[index] = newFloor;
                    changed = true;
                    break;
                }
                Console.WriteLine("Помилка: потрібне ціле число від 1 до 100 або порожній Enter.");
            }

            while (true)
            {
                Console.Write($"Ціна за місяць, грн [{monthlyPrices[index]:F0}]: ");
                string priceInput = Normalize(Console.ReadLine());
                if (priceInput.Length == 0) break;
                if (double.TryParse(priceInput, out double newPrice) && newPrice >= 500 && newPrice <= 500000)
                {
                    monthlyPrices[index] = newPrice;
                    changed = true;
                    break;
                }
                Console.WriteLine("Помилка: потрібне число від 500 до 500000 або порожній Enter.");
            }

            while (true)
            {
                Console.Write($"Дата публікації [{publicationDates[index]:dd.MM.yyyy}]: ");
                string dateInput = Normalize(Console.ReadLine());
                if (dateInput.Length == 0) break;
                if (DateTime.TryParseExact(dateInput, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime newDate)
                    && newDate.Year >= 1900 && newDate <= DateTime.Today)
                {
                    publicationDates[index] = newDate;
                    changed = true;
                    break;
                }
                Console.WriteLine("Помилка: введіть дату у форматі дд.мм.рррр або порожній Enter.");
            }

            while (true)
            {
                string currentRented = isRentedFlags[index] ? "так" : "ні";
                Console.Write($"Чи здано зараз [{currentRented}]: ");
                string rentedInput = Normalize(Console.ReadLine()).ToLower();
                if (rentedInput.Length == 0) break;
                if (rentedInput == "так") { isRentedFlags[index] = true; changed = true; break; }
                if (rentedInput == "ні") { isRentedFlags[index] = false; changed = true; break; }
                Console.WriteLine("Помилка: введіть «так», «ні» або порожній Enter.");
            }

            string currentDistName = GetDistrictName(distIds, distNames, distCount, districtIds[index]);
            Console.WriteLine("Активні райони:");
            for (int i = 0; i < distCount; i++)
            {
                if (distActive[i]) Console.WriteLine($"  {distIds[i]} - {distNames[i]}");
            }

            while (true)
            {
                Console.Write($"Код району [{districtIds[index]} - {currentDistName}]: ");
                string districtInput = Normalize(Console.ReadLine());
                if (districtInput.Length == 0) break;
                if (int.TryParse(districtInput, out int newDistrict))
                {
                    int dIdx = FindDistrictIndexById(distIds, distCount, newDistrict);
                    if (dIdx >= 0 && distActive[dIdx])
                    {
                        districtIds[index] = newDistrict;
                        changed = true;
                        break;
                    }
                }
                Console.WriteLine("Помилка: оберіть код активного району зі списку або натисніть Enter.");
            }

            if (changed) hasUnsavedChanges = true;
            Console.WriteLine($"\nОголошення №{ids[index]} успішно оновлено.");
        }

        static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",4} {"Адреса",-28} {"Кімн.",6} {"Площа",8} {"Пов.",5} {"Ціна/міс",11} {"Дата публ.",12} {"Здано",7} {"Район",-16}");
            Console.WriteLine(new string('-', 105));
        }

        static void PrintListingRow(
            int id, string address, int rooms, double area,
            int floor, double price, DateTime pubDate, bool isRented, string districtName)
        {
            string rentedMark = isRented ? "так" : "ні";
            Console.WriteLine(
                $"{id,4} {Fit(address, 28)} {rooms,6} {area,8:F1} {floor,5} {price,11:F0} {pubDate,12:dd.MM.yyyy} {rentedMark,7} {Fit(districtName, 16)}");
        }

        static void HandleSearchMenu(
            int[] ids, string[] addresses, int[] roomsCounts,
            double[] areas, int[] floors, double[] monthlyPrices,
            DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds,
            int count, int[] distIds, string[] distNames, int distCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Пошук неможливий.");
                return;
            }

            Console.WriteLine("Оберіть тип пошуку:");
            Console.WriteLine("  1 - Пошук за текстовими полями (адреса та район)");
            Console.WriteLine("  2 - Пошук за діапазоном місячної ціни");
            int searchType = ReadInt("Ваш вибір (1 або 2): ", 1, 2);
            Console.WriteLine();

            if (searchType == 1)
            {
                Console.WriteLine("Оберіть режим текстового пошуку:");
                Console.WriteLine("  1 - Будь-де в рядку (IndexOf)");
                Console.WriteLine("  2 - Тільки з початку значення (StartsWith)");
                int matchMode = ReadInt("Ваш вибір (1 або 2): ", 1, 2);
                bool onlyFromStart = (matchMode == 2);
                Console.WriteLine();

                Console.Write("Введіть пошуковий запит: ");
                string query = Normalize(Console.ReadLine());
                Console.WriteLine();

                if (query.Length == 0)
                {
                    Console.WriteLine("Нічого шукати: введено порожній запит.");
                    return;
                }

                SearchByTextFields(
                    ids, addresses, roomsCounts, areas, floors,
                    monthlyPrices, publicationDates, isRentedFlags, districtIds,
                    count, query, onlyFromStart, distIds, distNames, distCount);
            }
            else
            {
                double minPrice = ReadDouble("Мінімальна ціна, грн (0 - 500000): ", 0, 500000);
                double maxPrice = ReadDouble("Максимальна ціна, грн (0 - 500000): ", 0, 500000);
                Console.WriteLine();
                SearchByPriceRange(
                    ids, addresses, roomsCounts, areas, floors,
                    monthlyPrices, publicationDates, isRentedFlags, districtIds,
                    count, minPrice, maxPrice, distIds, distNames, distCount);
            }
        }

        static bool MatchesQuery(string source, string query, bool onlyFromStart)
        {
            if (source == null) return false;
            return onlyFromStart
                ? source.StartsWith(query, StringComparison.OrdinalIgnoreCase)
                : source.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static void SearchByTextFields(
            int[] ids, string[] addresses, int[] roomsCounts,
            double[] areas, int[] floors, double[] monthlyPrices,
            DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds,
            int count, string query, bool onlyFromStart,
            int[] distIds, string[] distNames, int distCount)
        {
            int foundCount = 0;

            for (int i = 0; i < count; i++)
            {
                string dName = GetDistrictName(distIds, distNames, distCount, districtIds[i]);
                bool matchAddress = MatchesQuery(addresses[i], query, onlyFromStart);
                bool matchDistrict = MatchesQuery(dName, query, onlyFromStart);

                if (matchAddress || matchDistrict)
                {
                    if (foundCount == 0)
                    {
                        Console.WriteLine($"{"№",4} {"Адреса",-28} {"Кімн.",6} {"Площа",8} {"Ціна/міс",11} {"Район",-16} {"Збіг у полі",-20}");
                        Console.WriteLine(new string('-', 98));
                    }

                    string matchedField = (matchAddress && matchDistrict)
                        ? "Адреса, Район"
                        : (matchAddress ? "Адреса" : "Район");

                    Console.WriteLine(
                        $"{ids[i],4} {Fit(addresses[i], 28)} {roomsCounts[i],6} {areas[i],8:F1} {monthlyPrices[i],11:F0} {Fit(dName, 16)} {Fit(matchedField, 20)}");
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                string modeDesc = onlyFromStart ? "з початку значення" : "будь-де в рядку";
                Console.WriteLine($"За запитом «{query}» ({modeDesc}) оголошень не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 98));
                Console.WriteLine($"Знайдено оголошень: {foundCount}.");
            }
        }

        static void SearchByPriceRange(
            int[] ids, string[] addresses, int[] roomsCounts,
            double[] areas, int[] floors, double[] monthlyPrices,
            DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds,
            int count, double fromPrice, double toPrice,
            int[] distIds, string[] distNames, int distCount)
        {
            if (fromPrice > toPrice)
            {
                Console.WriteLine("Помилка: нижня межа ціни не може бути більшою за верхню.");
                return;
            }

            int foundCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (monthlyPrices[i] >= fromPrice && monthlyPrices[i] <= toPrice)
                {
                    if (foundCount == 0) PrintTableHeader();
                    string dName = GetDistrictName(distIds, distNames, distCount, districtIds[i]);
                    PrintListingRow(
                        ids[i], addresses[i], roomsCounts[i], areas[i],
                        floors[i], monthlyPrices[i], publicationDates[i], isRentedFlags[i], dName);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"Оголошень із ціною від {fromPrice:F0} до {toPrice:F0} грн не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 105));
                Console.WriteLine($"Знайдено оголошень у діапазоні: {foundCount}.");
            }
        }

        static void AddListing(
            int[] ids, string[] addresses, int[] roomsCounts,
            double[] areas, int[] floors, double[] monthlyPrices,
            DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds,
            ref int count, ref int nextId, int capacity,
            int[] distIds, string[] distNames, bool[] distActive, int distCount,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Відмовлено в доступі: додавання оголошень доступне лише адміністратору.");
                return;
            }

            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене, видаліть зайві записи.");
                return;
            }

            if (!HasActiveDistricts(distActive, distCount))
            {
                Console.WriteLine("Помилка: у довіднику немає жодного активного району.");
                return;
            }

            string address = ReadAddress("Адреса (вулиця та номер будинку): ", 3, 80);
            int rooms = ReadInt("Кількість кімнат (1 - 20): ", 1, 20);
            double area = ReadDouble("Площа, м² (10 - 1000): ", 10, 1000);
            int floor = ReadInt("Поверх (1 - 100): ", 1, 100);
            double price = ReadDouble("Ціна за місяць, грн (500 - 500000): ", 500, 500000);
            DateTime pubDate = ReadDate("Дата публікації (дд.мм.рррр): ");
            bool isRented = ReadBool("Чи здано зараз (так/ні): ");
            int districtId = SelectActiveDistrictId(distIds, distNames, distActive, distCount);

            ids[count] = nextId;
            addresses[count] = address;
            roomsCounts[count] = rooms;
            areas[count] = area;
            floors[count] = floor;
            monthlyPrices[count] = price;
            publicationDates[count] = pubDate;
            isRentedFlags[count] = isRented;
            districtIds[count] = districtId;

            count++;
            nextId++;
            hasUnsavedChanges = true;

            Console.WriteLine($"\nДодано оголошення №{ids[count - 1]}. Усього записів: {count}.");
        }

        static void SeedDemoListings(
            int[] ids, string[] addresses, int[] roomsCounts,
            double[] areas, int[] floors, double[] monthlyPrices,
            DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds,
            ref int count, ref int nextId, int capacity, string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Відмовлено в доступі: заповнення тестовими даними доступне лише адміністратору.");
                return;
            }

            string[] demoAddresses =
            {
                "вул. Соборна; 14, кв. 5",
                "просп. Миру, 82, кв. 19",
                "вул. Шевченка, 7, кв. 3",
                "вул. Київська, 105, кв. 44",
                "бульв. Незалежності, 21, кв. 12",
                "вул. Академіка Корольова, корпус \"4-А\", під'їзд 2, кв. 118"
            };
            int[] demoRooms = { 1, 2, 3, 2, 1, 4 };
            double[] demoAreas = { 36.5, 54.0, 78.2, 49.0, 32.0, 96.5 };
            int[] demoFloors = { 3, 7, 2, 9, 5, 4 };
            double[] demoPrices = { 9500, 14000, 21500, 12500, 8800, 26000 };
            DateTime[] demoDates =
            {
                new DateTime(2026, 10, 12),
                new DateTime(2026, 10, 18),
                new DateTime(2026, 11, 2),
                new DateTime(2026, 11, 10),
                new DateTime(2026, 11, 19),
                new DateTime(2026, 11, 22)
            };
            bool[] demoRented = { false, true, false, false, true, false };
            int[] demoDistricts = { 1, 2, 1, 3, 2, 4 };

            int added = 0;
            for (int i = 0; i < demoAddresses.Length; i++)
            {
                if (count == capacity) break;

                ids[count] = nextId;
                addresses[count] = Normalize(demoAddresses[i]);
                roomsCounts[count] = demoRooms[i];
                areas[count] = demoAreas[i];
                floors[count] = demoFloors[i];
                monthlyPrices[count] = demoPrices[i];
                publicationDates[count] = demoDates[i];
                isRentedFlags[count] = demoRented[i];
                districtIds[count] = demoDistricts[i];

                count++;
                nextId++;
                added++;
            }

            if (added > 0) hasUnsavedChanges = true;
            Console.WriteLine($"Додано тестових оголошень: {added}. Усього записів у сховищі: {count}.");
        }

        static double CalculateAveragePricePerSqm(double[] monthlyPrices, double[] areas, int count)
        {
            if (count <= 0) return 0;

            double sumPricePerSqm = 0;
            int validCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (areas[i] > 0)
                {
                    sumPricePerSqm += monthlyPrices[i] / areas[i];
                    validCount++;
                }
            }

            return validCount > 0 ? sumPricePerSqm / validCount : 0;
        }

        static void PrintAllListings(
            int[] ids, string[] addresses, int[] roomsCounts,
            double[] areas, int[] floors, double[] monthlyPrices,
            DateTime[] publicationDates, bool[] isRentedFlags, int[] districtIds,
            int count, int[] distIds, string[] distNames, int distCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintTableHeader();

            for (int i = 0; i < count; i++)
            {
                string dName = GetDistrictName(distIds, distNames, distCount, districtIds[i]);
                PrintListingRow(
                    ids[i], addresses[i], roomsCounts[i], areas[i],
                    floors[i], monthlyPrices[i], publicationDates[i], isRentedFlags[i], dName);
            }

            Console.WriteLine(new string('-', 105));

            double overallAvgSqm = CalculateAveragePricePerSqm(monthlyPrices, areas, count);
            Console.WriteLine($"Записів: {count}. Загальна середня ціна за 1 м²: {overallAvgSqm:F2} грн/м².");
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: Оренда житла (Варіант №27)");
            Console.WriteLine("Сутності: Користувач, Оголошення (головна), Район (довідник).");
            Console.WriteLine("Файли даних: districts.txt, users.txt, listings.txt, listings.csv, districts.csv, import_log.txt.");
            Console.WriteLine("Обліковий запис адміністратора за замовчуванням: логін admin, пароль admin123.");
            Console.WriteLine("Підсумкова величина: середня ціна за квадратний метр по районах.");
        }
    }
}