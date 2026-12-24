
using DepthMapConverter.Geometry;
using DepthMapConverter.Models;
using DepthMapConverter.Visualizer;
using DepthMapConverter.Export;
using System;
using System.IO;
using System.Windows.Forms;

namespace DepthMapConverter
{
    public partial class Form1 : Form
    {
        private double[,]? depthMap;
        private Mesh? currentMesh;

        public Form1()
        {
            InitializeComponent();

            Text = "Конвертер карты глубины — ЛР3";
            Width = 750;
            Height = 600;

            Button loadButton = new Button
            {
                Text = "Загрузить карту глубины",
                Left = 30,
                Top = 30,
                Width = 220,
                Height = 40
            };

            Button exportButton = new Button
            {
                Text = "Экспортировать AMF",
                Left = 270,
                Top = 30,
                Width = 200,
                Height = 40,
                Enabled = false
            };

            Label resultLabel = new Label
            {
                Name = "resultLabel",
                Left = 30,
                Top = 100,
                Width = 650,
                Height = 420,
                Text = "Файл не загружен."
            };

            // Загрузка карты глубины
            loadButton.Click += (sender, e) =>
            {
                using OpenFileDialog dialog = new OpenFileDialog();

                dialog.Filter =
                    "Файлы карты глубины (*.dat)|*.dat";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    using BinaryReader reader =
                        new BinaryReader(File.OpenRead(dialog.FileName));

                    double heightValue = reader.ReadDouble();
                    double widthValue = reader.ReadDouble();

                    if (heightValue != Math.Truncate(heightValue) ||
                        widthValue != Math.Truncate(widthValue) ||
                        heightValue <= 0 ||
                        widthValue <= 0 ||
                        heightValue > int.MaxValue ||
                        widthValue > int.MaxValue)
                    {
                        throw new Exception(
                            "Некорректные размеры карты.");
                    }

                    int height = (int)heightValue;
                    int width = (int)widthValue;

                    if ((long)height * width > 100_000_000)
                    {
                        throw new Exception(
                            "Слишком большой размер карты.");
                    }

                    if (reader.BaseStream.Length !=
                        8L * height * width + 16)
                    {
                        throw new Exception(
                            "Размер файла не соответствует заголовку.");
                    }

                    depthMap = new double[height, width];

                    double minDepth = double.MaxValue;
                    double maxDepth = double.MinValue;
                    int nonZeroCount = 0;

                    // Чтение данных
                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            double value = reader.ReadDouble();

                            if (double.IsNaN(value) ||
                                double.IsInfinity(value))
                            {
                                throw new Exception(
                                    "Карта содержит некорректные значения.");
                            }

                            depthMap[y, x] = value;

                            if (value != 0.0)
                            {
                                nonZeroCount++;

                                minDepth = Math.Min(minDepth, value);
                                maxDepth = Math.Max(maxDepth, value);
                            }
                        }
                    }

                    if (nonZeroCount == 0)
                    {
                        throw new Exception(
                            "Карта не содержит данных о глубине.");
                    }

                    // Построение сетки
                    MeshBuilder builder = new MeshBuilder();

                    currentMesh = builder.Build(depthMap);

                    if (currentMesh.Points.Count == 0 ||
                        currentMesh.Polygons.Count == 0)
                    {
                        throw new Exception(
                            "Не удалось построить трехмерную модель.");
                    }

                    // Открытие окна визуализации
                    VisualizerForm visualizer =
                        new VisualizerForm(currentMesh);

                    visualizer.Show();

                    // Разрешаем экспорт
                    exportButton.Enabled = true;

                    // Вывод информации
                    resultLabel.Text =
                        $"Файл успешно загружен!\n\n" +
                        $"Высота: {height}\n" +
                        $"Ширина: {width}\n" +
                        $"Минимальная глубина: {minDepth:F6}\n" +
                        $"Максимальная глубина: {maxDepth:F6}\n\n" +
                        $"Всего значений: {height * width:N0}\n" +
                        $"Ненулевых значений: {nonZeroCount:N0}\n\n" +
                        $"Вершин модели: {currentMesh.Points.Count:N0}\n" +
                        $"Треугольников: {currentMesh.Polygons.Count:N0}\n" +
                        $"Размер файла: {reader.BaseStream.Length:N0} байт";
                }
                catch (Exception ex)
                {
                    currentMesh = null;
                    exportButton.Enabled = false;

                    MessageBox.Show(
                        ex.Message,
                        "Ошибка загрузки",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            };

            // Экспорт модели в AMF
            exportButton.Click += (sender, e) =>
            {
                if (currentMesh == null)
                {
                    MessageBox.Show("Сначала загрузите карту глубины.");
                    return;
                }

                using SaveFileDialog dialog = new SaveFileDialog();

                dialog.Filter = "Файлы AMF (*.amf)|*.amf";
                dialog.FileName = "DepthMap_14.amf";
                dialog.Title = "Экспорт трехмерной модели";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    AmfExporter exporter = new AmfExporter();

                    exporter.Export(currentMesh, dialog.FileName);

                    MessageBox.Show(
                        "Модель успешно экспортирована!\n\n" +
                        $"Файл: {dialog.FileName}\n" +
                        $"Вершин: {currentMesh.Points.Count:N0}\n" +
                        $"Треугольников: {currentMesh.Polygons.Count:N0}",
                        "Экспорт завершён",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Ошибка экспорта",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            };

            Controls.Add(loadButton);
            Controls.Add(exportButton);
            Controls.Add(resultLabel);
        }
    }
}
