using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.IO;

namespace direct_module
{
    public sealed class ChatMessageItem
    {
        public string ConversationId { get; init; } = "";

        public string Text { get; init; } = "";

        public string FileName { get; init; } = "";

        public string LocalFilePath { get; init; } = "";

        public bool IsFile => !string.IsNullOrWhiteSpace(LocalFilePath);

        public bool IsImage => IsFile && IsImageFileName(FileName);

        public Visibility ImageVisibility => IsImage ? Visibility.Visible : Visibility.Collapsed;

        public Visibility FileButtonVisibility => IsFile ? Visibility.Visible : Visibility.Collapsed;

        private BitmapImage? _imageSource;

        public BitmapImage? ImageSource
        {
            get
            {
                if (_imageSource != null)
                {
                    return _imageSource;
                }

                if (!IsImage || !File.Exists(LocalFilePath))
                {
                    return null;
                }

                string fullPath = Path.GetFullPath(LocalFilePath);
                if (!Uri.TryCreate(fullPath, UriKind.Absolute, out Uri? imageUri))
                {
                    return null;
                }

                _imageSource = new BitmapImage(imageUri);
                return _imageSource;
            }
        }

        public static bool IsImageFileName(string fileName)
        {
            string extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension is ".png" or ".jpg" or ".jpeg" or ".gif" or ".bmp" or ".webp";
        }
    }
}
