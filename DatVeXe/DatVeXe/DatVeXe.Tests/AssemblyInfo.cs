using Microsoft.VisualStudio.TestTools.UnitTesting;

// Không chạy song song để các test Selenium và EF thao tác DB không bị tranh chấp dữ liệu
[assembly: DoNotParallelize]
