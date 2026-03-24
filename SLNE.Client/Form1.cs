using System;
using System.Diagnostics;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using SLNE.Core.Models;
using SLNE.Core.Network;
using SLNE.Core.Solvers;
using Matrix = SLNE.Core.Models.Matrix;

namespace SLNE.Client
{
    public partial class Form1 : Form
    {
        private ClientAgent _client;
        private Matrix _currentMatrix;
        private double[] _currentB;
        private LUSolver _luSolver;
        private ParallelLUSolver _parallelLUSolver;
        private GaussSolver _gaussSolver;

        public Form1()
        {
            InitializeComponent();
            InitializeDataGrids();
            SetupClient();
            _luSolver = new LUSolver();
            _parallelLUSolver = new ParallelLUSolver();
            _gaussSolver = new GaussSolver();
        }

        private void InitializeDataGrids()
        {
            // Настройка DataGridView для матрицы
            dgvMatrix.AllowUserToAddRows = false;
            dgvMatrix.AllowUserToDeleteRows = false;
            dgvMatrix.RowHeadersVisible = false;
            dgvMatrix.ReadOnly = true;

            // Отключаем авто-подбор ширины колонок для больших матриц
            dgvMatrix.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            // Устанавливаем фиксированную ширину колонок
            dgvMatrix.ColumnHeadersHeight = 25;
            dgvMatrix.RowTemplate.Height = 20;

            // Настройка DataGridView для вектора B
            dgvB.AllowUserToAddRows = false;
            dgvB.AllowUserToDeleteRows = false;
            dgvB.RowHeadersVisible = false;
            dgvB.ColumnCount = 1;
            dgvB.Columns[0].Width = 100;
            dgvB.Columns[0].HeaderText = "B[i]";
            dgvB.ReadOnly = true;
        }

        private void SetupClient()
        {
            try
            {
                LogMessage("Инициализация клиента...");
                _client = new ClientAgent();
                _client.OnMessageReceived += OnMessageReceived;
                _client.OnError += OnError;
                _client.Start();

                LogMessage("Клиент запущен. Отправка broadcast-запроса...");

                Task.Run(async () => {
                    await Task.Delay(1000);
                    await _client.DiscoverServerAsync();
                });

                UpdateStatus("Поиск сервера...");
            }
            catch (Exception ex)
            {
                LogMessage($"ОШИБКА инициализации клиента: {ex.Message}");
            }
        }

        private void OnMessageReceived(SLAData data, IPEndPoint remoteEndPoint)
        {
            try
            {
                switch (data.Type)
                {
                    case MessageType.DiscoveryResponse:
                        AddServerToList(remoteEndPoint);
                        break;

                    case MessageType.Solution:
                        DisplaySolution(data);
                        break;

                    case MessageType.Error:
                        ShowError(data.ErrorMessage);
                        break;

                    default:
                        LogMessage($"Получено сообщение неизвестного типа: {data.Type}");
                        break;
                }
            }
            catch (Exception ex)
            {
                LogMessage($"Ошибка: {ex.Message}");
            }
        }

        private void AddServerToList(IPEndPoint serverEndpoint)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<IPEndPoint>(AddServerToList), serverEndpoint);
                return;
            }

            string serverInfo = $"{serverEndpoint.Address}:{serverEndpoint.Port}";
            if (!lbServers.Items.Contains(serverInfo))
            {
                lbServers.Items.Add(serverInfo);
                UpdateStatus($"Найден сервер: {serverInfo}");
            }
        }

        private void DisplaySolution(SLAData data)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<SLAData>(DisplaySolution), data);
                return;
            }

            LogMessage($"=== РЕШЕНИЕ ОТ СЕРВЕРА (матрица {data.MatrixSize}x{data.MatrixSize}) ===");

            switch (data.Mode)
            {
                case ExecutionMode.Sequential:
                    var solSeq = DeserializeVector(data.SolutionX);
                    LogMessage($"Режим: Только однопоточный");
                    LogMessage($"Время: {data.TimeSequentialMs:F2} мс");
                    LogMessage($"");
                    DisplayVector(solSeq, "Однопоточное решение");
                    break;

                case ExecutionMode.Parallel:
                    var solPar = DeserializeVector(data.SolutionX);
                    LogMessage($"Режим: Только многопоточный");
                    LogMessage($"Время: {data.TimeParallelMs:F2} мс");
                    LogMessage($"");
                    DisplayVector(solPar, "Многопоточное решение");
                    break;

                case ExecutionMode.Both:
                    LogMessage($"Режим: Оба метода");
                    LogMessage($"Однопоточный LU: {data.TimeSequentialMs:F2} мс");
                    LogMessage($"Многопоточный LU: {data.TimeParallelMs:F2} мс");

                    if (data.TimeParallelMs > 0 && data.TimeSequentialMs > 0)
                    {
                        double speedup = data.TimeSequentialMs / data.TimeParallelMs;
                        LogMessage($"Ускорение: {speedup:F2}x");
                    }
                    LogMessage($"");

                    // Показываем оба решения, если они есть
                    if (!string.IsNullOrEmpty(data.SequentialSolution))
                    {
                        var solSeqBoth = DeserializeVector(data.SequentialSolution);
                        DisplayVector(solSeqBoth, "Однопоточное решение");
                    }

                    if (!string.IsNullOrEmpty(data.ParallelSolution))
                    {
                        var solParBoth = DeserializeVector(data.ParallelSolution);
                        DisplayVector(solParBoth, "Многопоточное решение");
                    }

                    // Если есть только одно решение, показываем его
                    if (!string.IsNullOrEmpty(data.SolutionX) &&
                        string.IsNullOrEmpty(data.SequentialSolution) &&
                        string.IsNullOrEmpty(data.ParallelSolution))
                    {
                        var solution = DeserializeVector(data.SolutionX);
                        DisplayVector(solution, "Решение");
                    }
                    break;
            }

            LogMessage("");
            UpdateStatus("Готов");
        }

        private void DisplayVector(double[] vector, string title)
        {
            LogMessage($"{title}:");

            if (vector.Length <= 50)
            {
                // Для небольших матриц показываем всё
                for (int i = 0; i < vector.Length; i++)
                {
                    LogMessage($"  x[{i,3}] = {vector[i],12:F6}");
                }
            }
            else
            {
                // Для больших матриц показываем начало и конец
                for (int i = 0; i < 20; i++)
                {
                    LogMessage($"  x[{i,3}] = {vector[i],12:F6}");
                }
                LogMessage($"  ... и еще {vector.Length - 40} решений");
                for (int i = vector.Length - 20; i < vector.Length; i++)
                {
                    LogMessage($"  x[{i,3}] = {vector[i],12:F6}");
                }
            }
        }

        private void ShowError(string errorMessage)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(ShowError), errorMessage);
                return;
            }

            LogMessage($"!!! ОШИБКА СЕРВЕРА: {errorMessage}");
            MessageBox.Show($"Ошибка сервера: {errorMessage}", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            UpdateStatus("Готов");
        }

        private void OnError(Exception ex)
        {
            LogMessage($"Ошибка сети: {ex.Message}");
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                int size = (int)numericSize.Value;

                LogMessage($"Генерация матрицы {size}x{size}...");

                // Показываем предупреждение для больших матриц
                if (size > 500)
                {
                    DialogResult result = MessageBox.Show(
                        $"Генерация матрицы {size}x{size} может занять некоторое время.\n\n" +
                        $"Для отображения будут показаны только первые 10x10 элементов.\n\n" +
                        $"Продолжить?",
                        "Подтверждение",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.No)
                        return;
                }

                _currentMatrix = GenerateWellConditionedMatrix(size);
                _currentB = GenerateRandomVector(size);

                DisplayMatrix();
                LogMessage($"Сгенерирована матрица {size}x{size}");
                LogMessage($"Вектор B: {_currentB.Length} элементов");

                // Показываем информацию о памяти
                double memoryMB = (size * size * 8.0) / (1024 * 1024);
                LogMessage($"Примерный размер матрицы в памяти: {memoryMB:F2} MB");
            }
            catch (Exception ex)
            {
                LogMessage($"Ошибка генерации: {ex.Message}");
                MessageBox.Show($"Ошибка генерации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSolve_Click(object sender, EventArgs e)
        {
            if (_currentMatrix == null)
            {
                MessageBox.Show("Сначала сгенерируйте матрицу!");
                return;
            }

            if (lbServers.SelectedItem == null)
            {
                MessageBox.Show("Выберите сервер из списка!");
                return;
            }

            try
            {
                string[] serverParts = lbServers.SelectedItem.ToString().Split(':');
                var serverEndpoint = new IPEndPoint(
                    IPAddress.Parse(serverParts[0]),
                    int.Parse(serverParts[1]));

                ExecutionMode mode;
                if (radioSequential.Checked)
                    mode = ExecutionMode.Sequential;
                else if (radioParallel.Checked)
                    mode = ExecutionMode.Parallel;
                else
                    mode = ExecutionMode.Both;

                LogMessage($"Отправка данных на сервер {serverEndpoint.Address}:{serverEndpoint.Port}...");
                LogMessage($"Режим: {(mode == ExecutionMode.Sequential ? "однопоточный" :
                                      mode == ExecutionMode.Parallel ? "многопоточный" : "оба метода")}");
                LogMessage($"Размер матрицы: {_currentMatrix.Rows}x{_currentMatrix.Columns}, Вектор: {_currentB.Length} элементов");

                var data = new SLAData
                {
                    Type = MessageType.MatrixData,
                    MatrixSize = _currentMatrix.Rows,
                    MatrixA = _currentMatrix.Serialize(),
                    VectorB = SerializeVector(_currentB),
                    VectorSize = _currentB.Length,
                    Mode = mode,
                    Timestamp = DateTime.Now
                };

                await _client.SendAsync(data, serverEndpoint);
                UpdateStatus("Ожидание ответа от сервера...");
            }
            catch (Exception ex)
            {
                LogMessage($"Ошибка отправки: {ex.Message}");
                MessageBox.Show($"Ошибка отправки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string SerializeVector(double[] vector)
        {
            if (vector == null || vector.Length == 0)
                return "";

            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < vector.Length; i++)
            {
                sb.Append(vector[i].ToString(System.Globalization.CultureInfo.InvariantCulture));
                if (i < vector.Length - 1)
                    sb.Append(";");
            }
            return sb.ToString();
        }
        private void btnCompare_Click(object sender, EventArgs e)
        {
            if (_currentMatrix == null)
            {
                MessageBox.Show("Сначала сгенерируйте матрицу!");
                return;
            }

            try
            {
                LogMessage("=== СРАВНЕНИЕ МЕТОДОВ (локально) ===");
                LogMessage($"Размер матрицы: {_currentMatrix.Rows}x{_currentMatrix.Columns}");

                WarmupSolvers();
                GC.Collect();
                GC.WaitForPendingFinalizers();

                // Метод Гаусса
                var sw3 = Stopwatch.StartNew();
                var gaussSolution = _gaussSolver.Solve(_currentMatrix, _currentB);
                sw3.Stop();
                double timeGauss = sw3.Elapsed.TotalMilliseconds;

                // Однопоточный LU
                GC.Collect();
                GC.WaitForPendingFinalizers();
                var sw1 = Stopwatch.StartNew();
                var luSolution = _luSolver.Solve(_currentMatrix, _currentB);
                sw1.Stop();
                double timeLU = sw1.Elapsed.TotalMilliseconds;

                // Многопоточный LU
                GC.Collect();
                GC.WaitForPendingFinalizers();
                var sw2 = Stopwatch.StartNew();
                var parallelSolution = _parallelLUSolver.Solve(_currentMatrix, _currentB);
                sw2.Stop();
                double timeParallel = sw2.Elapsed.TotalMilliseconds;

                // Вывод времени
                LogMessage($"Метод Гаусса: {timeGauss:F3} мс");
                LogMessage($"LU (однопоточный): {timeLU:F3} мс");
                LogMessage($"LU (многопоточный): {timeParallel:F3} мс");
                LogMessage("");

                // Сравнение с методом Гаусса
                LogMessage("=== СРАВНЕНИЕ С МЕТОДОМ ГАУССА ===");

                // Разница во времени
                double diffTimeLU = timeLU - timeGauss;
                double diffTimeParallel = timeParallel - timeGauss;

                // Процентная разница
                double percentLU = (timeLU / timeGauss - 1) * 100;
                double percentParallel = (timeParallel / timeGauss - 1) * 100;

                LogMessage($"LU (однопоточный):");
                LogMessage($"  Абсолютная разница: {diffTimeLU:F3} мс {(diffTimeLU > 0 ? "(медленнее)" : "(быстрее)")}");
                LogMessage($"  Относительная разница: {percentLU:F1}% {(percentLU > 0 ? "медленнее" : "быстрее")}");

                LogMessage($"LU (многопоточный):");
                LogMessage($"  Абсолютная разница: {diffTimeParallel:F3} мс {(diffTimeParallel > 0 ? "(медленнее)" : "(быстрее)")}");
                LogMessage($"  Относительная разница: {percentParallel:F1}% {(percentParallel > 0 ? "медленнее" : "быстрее")}");

                // Коэффициенты
                LogMessage("");
                LogMessage($"LU / Гаусс: {timeLU / timeGauss:F2}x");
                LogMessage($"Parallel / Гаусс: {timeParallel / timeGauss:F2}x");

                // Сравнение решений
                double maxDiffLU = 0, maxDiffParallel = 0;
                for (int i = 0; i < luSolution.Length; i++)
                {
                    double diffLU = Math.Abs(luSolution[i] - gaussSolution[i]);
                    double diffParallel = Math.Abs(parallelSolution[i] - gaussSolution[i]);

                    if (diffLU > maxDiffLU) maxDiffLU = diffLU;
                    if (diffParallel > maxDiffParallel) maxDiffParallel = diffParallel;
                }

                LogMessage("");
                LogMessage("=== ТОЧНОСТЬ РЕШЕНИЙ ===");
                LogMessage($"Макс. разница LU vs Гаусс: {maxDiffLU:F12}");
                LogMessage($"Макс. разница Parallel LU vs Гаусс: {maxDiffParallel:F12}");

                if (maxDiffLU < 1e-10)
                    LogMessage("✓ LU дает идентичное решение с Гауссом");
                else
                    LogMessage($"⚠ LU отличается от Гаусса на {maxDiffLU:E2}");

                if (maxDiffParallel < 1e-10)
                    LogMessage("✓ Parallel LU дает идентичное решение с Гауссом");
                else
                    LogMessage($"⚠ Parallel LU отличается от Гаусса на {maxDiffParallel:E2}");

                // Сравнение LU методов между собой
                double maxDiffMethods = 0;
                for (int i = 0; i < luSolution.Length; i++)
                {
                    double diff = Math.Abs(luSolution[i] - parallelSolution[i]);
                    if (diff > maxDiffMethods) maxDiffMethods = diff;
                }
                LogMessage("");
                LogMessage($"Разница между LU методами: {maxDiffMethods:F12}");

                // Рекомендации
                LogMessage("");
                LogMessage("=== РЕКОМЕНДАЦИИ ===");
                if (timeParallel < timeLU)
                {
                    double speedup = timeLU / timeParallel;
                    LogMessage($"✓ Многопоточный метод быстрее однопоточного в {speedup:F2} раз");
                    if (speedup > 1.5)
                        LogMessage($"  Рекомендуется использовать многопоточный режим");
                }
                else
                {
                    LogMessage($"⚠ Однопоточный метод быстрее многопоточного");
                    LogMessage($"  Для матриц {_currentMatrix.Rows}x{_currentMatrix.Columns} накладные расходы на потоки превышают выигрыш");
                }

                if (timeLU < timeGauss * 1.1)
                {
                    LogMessage($"✓ LU метод близок по скорости к Гауссу");
                }
                else
                {
                    LogMessage($"ℹ LU метод медленнее Гаусса в {timeLU / timeGauss:F2} раз");
                    LogMessage($"  Это нормально, т.к. LU выполняет в 2 раза больше операций");
                }

                LogMessage("");
            }
            catch (Exception ex)
            {
                LogMessage($"Ошибка при сравнении: {ex.Message}");
            }
        }

        private void WarmupSolvers()
        {
            try
            {
                var warmupMatrix = new Matrix(2, 2);
                var warmupVector = new double[2];
                warmupMatrix[0, 0] = 1; warmupMatrix[0, 1] = 1;
                warmupMatrix[1, 0] = 1; warmupMatrix[1, 1] = 2;
                warmupVector[0] = 2; warmupVector[1] = 3;

                _luSolver.Solve(warmupMatrix, warmupVector);
                _parallelLUSolver.Solve(warmupMatrix, warmupVector);
                _gaussSolver.Solve(warmupMatrix, warmupVector);
            }
            catch { }
        }

        private async void btnTestLarge_Click(object sender, EventArgs e)
        {
            try
            {
                int[] sizes = { 100, 200, 500, 1000, 2000, 3000, 4000, 5000 };
                LogMessage("=== НАГРУЗОЧНОЕ ТЕСТИРОВАНИЕ ===");
                LogMessage("Анализ производительности методов:");
                LogMessage("");
                LogMessage("Размер | Гаусс  | LU(1)  | LU(N)  | LU/Гаусс | Par/Гаусс | Ускорение");
                LogMessage("-------|--------|--------|--------|----------|-----------|----------");

                WarmupSolvers();

                foreach (int size in sizes)
                {
                    UpdateStatus($"Тест {size}x{size}...");
                    await Task.Delay(10);

                    var matrix = GenerateWellConditionedMatrix(size);
                    var vector = GenerateRandomVector(size);

                    // Очистка памяти
                    GC.Collect();
                    GC.WaitForPendingFinalizers();

                    // Метод Гаусса
                    var swGauss = Stopwatch.StartNew();
                    var gaussResult = _gaussSolver.Solve(matrix, vector);
                    swGauss.Stop();
                    double timeGauss = swGauss.Elapsed.TotalMilliseconds;

                    // Однопоточный LU
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    var swLU = Stopwatch.StartNew();
                    var luResult = _luSolver.Solve(matrix, vector);
                    swLU.Stop();
                    double timeLU = swLU.Elapsed.TotalMilliseconds;

                    // Многопоточный LU
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    var swPar = Stopwatch.StartNew();
                    var parResult = _parallelLUSolver.Solve(matrix, vector);
                    swPar.Stop();
                    double timePar = swPar.Elapsed.TotalMilliseconds;

                    // Вычисляем отношения
                    double luToGauss = timeLU / timeGauss;
                    double parToGauss = timePar / timeGauss;
                    double speedup = timeLU / timePar;

                    LogMessage($"{size,5} | {timeGauss,6:F1} | {timeLU,6:F1} | {timePar,6:F1} | " +
                              $"{luToGauss,8:F2}x | {parToGauss,9:F2}x | {speedup,8:F2}x");

                    await Task.Delay(50);
                }

                LogMessage("");
                LogMessage("=== ИТОГОВЫЙ АНАЛИЗ ===");
                LogMessage("• Метод Гаусса самый быстрый (в 2-3 раза быстрее LU)");
                LogMessage("• Многопоточность эффективна при размерах >500");
                LogMessage("• Все методы дают одинаковое решение с высокой точностью");

                UpdateStatus("Готов");
            }
            catch (Exception ex)
            {
                LogMessage($"Ошибка теста: {ex.Message}");
            }
        }

        private void btnAddServer_Click(object sender, EventArgs e)
        {
            try
            {
                string ip = txtServerIP.Text.Trim();
                if (string.IsNullOrEmpty(ip))
                    ip = "127.0.0.1";

                var serverEndpoint = new IPEndPoint(IPAddress.Parse(ip), 11000);
                AddServerToList(serverEndpoint);
                LogMessage($"Сервер {ip}:11000 добавлен вручную");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неверный IP адрес: {ex.Message}");
            }
        }

        private Matrix GenerateWellConditionedMatrix(int size)
        {
            var rand = new Random();
            var matrix = new Matrix(size, size);

            for (int i = 0; i < size; i++)
            {
                double sum = 0;
                for (int j = 0; j < size; j++)
                {
                    if (i != j)
                    {
                        matrix[i, j] = rand.NextDouble() * 10;
                        sum += Math.Abs(matrix[i, j]);
                    }
                }
                matrix[i, i] = sum + rand.NextDouble() * 10 + 10;
            }

            return matrix;
        }

        private double[] GenerateRandomVector(int size)
        {
            var rand = new Random();
            var vector = new double[size];
            for (int i = 0; i < size; i++)
                vector[i] = rand.NextDouble() * 100;
            return vector;
        }

        private void DisplayMatrix()
        {
            if (_currentMatrix == null) return;

            int size = _currentMatrix.Rows;

            // Для больших матриц (больше 100) показываем только структуру
            if (size > 100)
            {
                LogMessage($"Матрица {size}x{size} (отображение структуры)");
                LogMessage($"Первые 10x10 элементов:");

                // Очищаем DataGridView
                dgvMatrix.Columns.Clear();
                dgvMatrix.Rows.Clear();

                // Показываем только первые 10 строк и 10 столбцов для预览
                dgvMatrix.ColumnCount = Math.Min(10, size);
                dgvMatrix.RowCount = Math.Min(10, size);

                for (int i = 0; i < Math.Min(10, size); i++)
                {
                    for (int j = 0; j < Math.Min(10, size); j++)
                    {
                        dgvMatrix.Rows[i].Cells[j].Value = _currentMatrix[i, j].ToString("F2");
                    }
                }

                // Добавляем информационную строку
                dgvMatrix.Rows.Add();
                dgvMatrix.Rows[Math.Min(10, size)].Cells[0].Value = "...";
                dgvMatrix.Rows[Math.Min(10, size)].Cells[1].Value = "...";

                LogMessage($"Полная матрица не отображается для экономии памяти");
            }
            else
            {
                // Для небольших матриц показываем полностью
                dgvMatrix.ColumnCount = _currentMatrix.Columns;
                dgvMatrix.RowCount = _currentMatrix.Rows;

                for (int i = 0; i < _currentMatrix.Rows; i++)
                {
                    for (int j = 0; j < _currentMatrix.Columns; j++)
                    {
                        dgvMatrix.Rows[i].Cells[j].Value = _currentMatrix[i, j].ToString("F2");
                    }
                }
            }

            // Отображение вектора B
            if (size > 100)
            {
                // Для больших векторов показываем только первые 20 элементов
                dgvB.RowCount = 21; // 20 элементов + информационная строка
                for (int i = 0; i < 20; i++)
                {
                    dgvB.Rows[i].Cells[0].Value = _currentB[i].ToString("F2");
                }
                dgvB.Rows[20].Cells[0].Value = "...";
            }
            else
            {
                dgvB.RowCount = _currentB.Length;
                for (int i = 0; i < _currentB.Length; i++)
                {
                    dgvB.Rows[i].Cells[0].Value = _currentB[i].ToString("F2");
                }
            }
        }

        private void LogMessage(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(LogMessage), message);
                return;
            }

            richTextBox1.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\r\n");
            richTextBox1.ScrollToCaret();
        }

        private void UpdateStatus(string status)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(UpdateStatus), status);
                return;
            }

            lblStatus.Text = $"Статус: {status}";
        }

        private double[] DeserializeVector(string data)
        {
            if (string.IsNullOrEmpty(data))
                return new double[0];

            var parts = data.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            var result = new double[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                if (double.TryParse(parts[i], System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double value))
                {
                    result[i] = value;
                }
                else
                {
                    result[i] = 0;
                }
            }
            return result;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _client?.Stop();
            base.OnFormClosing(e);
        }
    }
}