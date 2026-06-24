using BarbaAgenda.BLL.Services.Interfaces;
using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace BarbaAgenda.BLL.Services;

public class RelatorioService : IRelatorioService
{
    private static bool _browserDownloaded = false;
    private static readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<byte[]> GerarPdfAsync(string html)
    {
        var executablePath = Environment.GetEnvironmentVariable("PUPPETEER_EXECUTABLE_PATH");

        if (string.IsNullOrWhiteSpace(executablePath))
            await GarantirChromiumAsync();

        var browser = await Puppeteer.LaunchAsync(new LaunchOptions
        {
            Headless = true,
            ExecutablePath = string.IsNullOrWhiteSpace(executablePath)
                ? null
                : executablePath,
            Args = new[]
            {
                "--no-sandbox",
                "--disable-setuid-sandbox",
                "--disable-dev-shm-usage",
                "--disable-accelerated-2d-canvas",
                "--no-first-run",
                "--no-zygote",
                "--single-process",
                "--disable-gpu"
            }
        });

        try
        {
            var page = await browser.NewPageAsync();

            await page.SetContentAsync(html, new NavigationOptions
            {
                WaitUntil = new[] { WaitUntilNavigation.DOMContentLoaded }
            });

            return await page.PdfDataAsync(new PdfOptions
            {
                Format = PaperFormat.A4,
                PrintBackground = true,
                MarginOptions = new MarginOptions
                {
                    Top = "20px",
                    Bottom = "20px",
                    Left = "20px",
                    Right = "20px"
                }
            });
        }
        finally
        {
            await browser.CloseAsync();
        }
    }

    private async Task GarantirChromiumAsync()
    {
        if (_browserDownloaded)
            return;

        await _lock.WaitAsync();
        try
        {
            if (_browserDownloaded)
                return;

            var fetcher = new BrowserFetcher();
            await fetcher.DownloadAsync();
            _browserDownloaded = true;
        }
        finally
        {
            _lock.Release();
        }
    }
}