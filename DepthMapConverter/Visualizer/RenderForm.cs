
using System;
using System.Drawing;
using System.Windows.Forms;
using DepthMapConverter.Models;
using DepthMapConverter.Config;
using DepthMapConverter.Rendering;

namespace DepthMapConverter.Visualizer
{
    public class RenderForm : Form
    {
        private readonly Mesh mesh;
        private readonly AppConfig config;

        private readonly PictureBox pictureBox;
        private readonly Rasterizer rasterizer;

        public RenderForm(Mesh mesh, AppConfig config)
        {
            this.mesh = mesh;
            this.config = config;

            Text = "DepthMapConverter — визуализация";
            Width = 1100;
            Height = 800;
            StartPosition = FormStartPosition.CenterScreen;

            pictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            Controls.Add(pictureBox);

            rasterizer = new Rasterizer();

            Shown += RenderForm_Shown;
        }

        private void RenderForm_Shown(object? sender, EventArgs e)
        {
            RenderScene();
        }

        private void RenderScene()
        {
            ReflectionModel model;

            switch (config.ReflectionModel.ToLower())
            {
                case "lambert":
                    model = new LambertModel();
                    break;

                case "blinnphong":
                    model = new BlinnPhongModel();
                    break;

                case "torrancesparrow":
                    model = new TorranceSparrowModel();
                    break;

                default:
                    throw new InvalidOperationException(
                        "Неизвестная модель отражения: " +
                        config.ReflectionModel
                    );
            }

            Vector3D lightPosition = new Vector3D(
                config.Light.X,
                config.Light.Y,
                config.Light.Z
            );

            Vector3D cameraPosition = new Vector3D(
                config.Camera.X,
                config.Camera.Y,
                config.Camera.Z
            );

            Bitmap image = rasterizer.Render(
                mesh,
                1000,
                700,
                model,
                lightPosition,
                cameraPosition
            );

            Image? oldImage = pictureBox.Image;
            pictureBox.Image = image;
            oldImage?.Dispose();
        }
    }
}
