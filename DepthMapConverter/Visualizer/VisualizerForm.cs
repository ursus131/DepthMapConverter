
using System;
using System.Windows.Forms;
using OpenTK.GLControl;
using OpenTK.Windowing.Common;
using OpenTK.Graphics.OpenGL;
using DepthMapConverter.Models;

namespace DepthMapConverter.Visualizer
{
    public partial class VisualizerForm : Form
    {
        private readonly GLControl glControl;
        private readonly Mesh mesh;

        private float rotationX = 20f;
        private float rotationY = -20f;
        private float cameraDistance = 3.5f;

        private float centerX;
        private float centerY;
        private float centerZ;
        private float modelScale = 1f;

        private bool dragging = false;
        private bool wireframe = false;

        private int lastMouseX;
        private int lastMouseY;

        public VisualizerForm(Mesh mesh)
        {
            this.mesh = mesh;

            InitializeComponent();

            Text = "3D-визуализация карты глубины";
            Width = 1000;
            Height = 750;
            KeyPreview = true;

            glControl = new GLControl(new GLControlSettings
            {
                API = ContextAPI.OpenGL,
                APIVersion = new Version(3, 3, 0, 0),
                Profile = ContextProfile.Compatability
            });

            glControl.Dock = DockStyle.Fill;
            Controls.Add(glControl);

            CalculateModelBounds();

            glControl.Paint += GlControl_Paint;
            glControl.Resize += GlControl_Resize;

            glControl.MouseDown += GlControl_MouseDown;
            glControl.MouseUp += GlControl_MouseUp;
            glControl.MouseMove += GlControl_MouseMove;
            glControl.MouseWheel += GlControl_MouseWheel;

            KeyDown += VisualizerForm_KeyDown;
        }

        // Вычисление центра и масштаба модели
        private void CalculateModelBounds()
        {
            if (mesh.Points.Count == 0)
                return;

            double minX = double.MaxValue;
            double minY = double.MaxValue;
            double minZ = double.MaxValue;

            double maxX = double.MinValue;
            double maxY = double.MinValue;
            double maxZ = double.MinValue;

            foreach (var point in mesh.Points)
            {
                minX = Math.Min(minX, point.X);
                minY = Math.Min(minY, point.Y);
                minZ = Math.Min(minZ, point.Z);

                maxX = Math.Max(maxX, point.X);
                maxY = Math.Max(maxY, point.Y);
                maxZ = Math.Max(maxZ, point.Z);
            }

            centerX = (float)((minX + maxX) / 2.0);
            centerY = (float)((minY + maxY) / 2.0);
            centerZ = (float)((minZ + maxZ) / 2.0);

            double sizeX = maxX - minX;
            double sizeY = maxY - minY;
            double sizeZ = maxZ - minZ;

            double maxSize = Math.Max(
                Math.Max(sizeX, sizeY),
                Math.Max(sizeZ, 1.0)
            );

            modelScale = (float)(2.0 / maxSize);
        }

        // Изменение размера окна
        private void GlControl_Resize(object? sender, EventArgs e)
        {
            if (!glControl.HasValidContext)
                return;

            glControl.MakeCurrent();

            GL.Viewport(
                0,
                0,
                glControl.Width,
                glControl.Height
            );

            glControl.Invalidate();
        }

        // Отрисовка модели
        private void GlControl_Paint(object? sender, PaintEventArgs e)
        {
            if (!glControl.HasValidContext)
                return;

            glControl.MakeCurrent();

            GL.Viewport(
                0,
                0,
                glControl.Width,
                glControl.Height
            );

            GL.ClearColor(0.055f, 0.075f, 0.11f, 1.0f);

            GL.Clear(
                ClearBufferMask.ColorBufferBit |
                ClearBufferMask.DepthBufferBit
            );

            GL.Enable(EnableCap.DepthTest);
            GL.Enable(EnableCap.Lighting);
            GL.Enable(EnableCap.Light0);
            GL.Enable(EnableCap.ColorMaterial);
            GL.Enable(EnableCap.Normalize);

            GL.ColorMaterial(
                MaterialFace.FrontAndBack,
                ColorMaterialParameter.AmbientAndDiffuse
            );

            GL.Light(
                LightName.Light0,
                LightParameter.Position,
                new float[] { -0.5f, 0.8f, 1.0f, 0.0f }
            );

            GL.Light(
                LightName.Light0,
                LightParameter.Ambient,
                new float[] { 0.25f, 0.25f, 0.25f, 1.0f }
            );

            GL.Light(
                LightName.Light0,
                LightParameter.Diffuse,
                new float[] { 0.85f, 0.85f, 0.85f, 1.0f }
            );

            GL.ShadeModel(ShadingModel.Smooth);

            // Настройка перспективной проекции
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();

            double aspect =
                (double)glControl.Width /
                Math.Max(glControl.Height, 1);

            double near = 0.1;
            double far = 100.0;
            double top = near * Math.Tan(Math.PI / 8.0);
            double right = top * aspect;

            GL.Frustum(
                -right, right,
                -top, top,
                near, far
            );

            // Положение камеры
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadIdentity();

            GL.Translate(0.0, 0.0, -cameraDistance);

            GL.Rotate(rotationX, 1.0, 0.0, 0.0);
            GL.Rotate(rotationY, 0.0, 1.0, 0.0);

            GL.Scale(modelScale, modelScale, modelScale);

            GL.Translate(
                -centerX,
                -centerY,
                -centerZ
            );

            // Режим отображения поверхности
            GL.PolygonMode(
                MaterialFace.FrontAndBack,
                wireframe ? PolygonMode.Line : PolygonMode.Fill
            );

            GL.Color3(0.26f, 0.72f, 0.90f);

            // Отрисовка всех треугольников
            GL.Begin(PrimitiveType.Triangles);

            foreach (var polygon in mesh.Polygons)
            {
                var a = mesh.Points[polygon.A];
                var b = mesh.Points[polygon.B];
                var c = mesh.Points[polygon.C];

                // Расчёт нормали треугольника
                double abX = b.X - a.X;
                double abY = b.Y - a.Y;
                double abZ = b.Z - a.Z;

                double acX = c.X - a.X;
                double acY = c.Y - a.Y;
                double acZ = c.Z - a.Z;

                double nx = abY * acZ - abZ * acY;
                double ny = abZ * acX - abX * acZ;
                double nz = abX * acY - abY * acX;

                GL.Normal3(nx, ny, nz);

                GL.Vertex3(a.X, a.Y, a.Z);
                GL.Vertex3(b.X, b.Y, b.Z);
                GL.Vertex3(c.X, c.Y, c.Z);
            }

            GL.End();

            glControl.SwapBuffers();
        }

        // Начало вращения мышью
        private void GlControl_MouseDown(
            object? sender,
            MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                dragging = true;

                lastMouseX = e.X;
                lastMouseY = e.Y;

                glControl.Focus();
            }
        }

        // Окончание вращения
        private void GlControl_MouseUp(
            object? sender,
            MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                dragging = false;
        }

        // Вращение модели
        private void GlControl_MouseMove(
            object? sender,
            MouseEventArgs e)
        {
            if (!dragging)
                return;

            rotationY += (e.X - lastMouseX) * 0.5f;
            rotationX += (e.Y - lastMouseY) * 0.5f;

            lastMouseX = e.X;
            lastMouseY = e.Y;

            glControl.Invalidate();
        }

        // Приближение и отдаление
        private void GlControl_MouseWheel(
            object? sender,
            MouseEventArgs e)
        {
            cameraDistance -= e.Delta * 0.002f;

            cameraDistance = Math.Max(
                1.2f,
                Math.Min(12.0f, cameraDistance)
            );

            glControl.Invalidate();
        }

        // Переключение каркасного режима клавишей W
        private void VisualizerForm_KeyDown(
            object? sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W)
            {
                wireframe = !wireframe;
                glControl.Invalidate();
            }
        }
    }
}
