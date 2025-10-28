using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using System.Threading; // <-- THÊM VÀO ĐỂ DÙNG SLEEP

[TestFixture]
public class DuAn1_UITests
{
    private IWebDriver _driver;
    private WebDriverWait _wait;
    private string _baseUrl = "https://localhost:7219"; // !!! THAY BẰNG URL PROJECT CỦA BẠN

    [SetUp]
    public void Setup()
    {
        _driver = new EdgeDriver(); // <-- ĐÃ SỬA
        _driver.Manage().Window.Maximize();
        _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
    }

    [TearDown]
    public void TearDown()
    {
        if (_driver != null)
        {
            _driver.Quit();
            _driver.Dispose();
        }
        _wait = null!;
    }

    [Test]
    public void TC01_DangKyTaiKhoan_HopLe()
    {
        // Arrange
        var testData = new
        {
            Email = "User123@gmail.com",
            Ten = "Văn Test",
            TenNguoiDung = "Duong",
            Ho = "Nguyễn",
            MatKhau = "Matkhau@123",
            SDT = "0123456789",
            XacNhanMatKhau = "Matkhau@123",
            DiaChi = "123 Đường ABC, Quận XYZ"
        };

        // Act
        _driver.Navigate().GoToUrl(_baseUrl + "/Auth/Register");
        Thread.Sleep(1000); // Dừng 1 giây để xem

        _driver.FindElement(By.Id("Email")).SendKeys(testData.Email);
        _driver.FindElement(By.Id("FirstName")).SendKeys(testData.Ten);
        _driver.FindElement(By.Id("Username")).SendKeys(testData.TenNguoiDung);
        _driver.FindElement(By.Id("LastName")).SendKeys(testData.Ho);
        _driver.FindElement(By.Id("Password")).SendKeys(testData.MatKhau);
        _driver.FindElement(By.Id("PhoneNumber")).SendKeys(testData.SDT);
        _driver.FindElement(By.Id("ConfirmPassword")).SendKeys(testData.XacNhanMatKhau);
        _driver.FindElement(By.Id("Address")).SendKeys(testData.DiaChi);
        Thread.Sleep(1000);

        _driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();
        Thread.Sleep(1000); // Dừng 1 giây để xem

        _wait.Until(d => d.Url.Contains("/Auth/Login"));
        Assert.That(_driver.Url.Contains("/Auth/Login"), Is.True, "Đăng ký không thành công, không chuyển về trang đăng nhập.");
    }

    [Test]

    public void TC02_DangKyTaiKhoan_EmailDaTonTai()
    {
        var testData = new
        {
            Email = "User123@gmail.com",
            Ten = "Văn Test Lỗi",
            TenNguoiDung = "nguyenvantest_l1oi",
            Ho = "Nguyễn",
            MatKhau = "Matkhau@123",
            SDT = "0123456999",
            XacNhanMatKhau = "Matkhau@123",
            DiaChi = "123 Đường ABC, Quận Lỗi"
        };

        var expectedErrors = new List<string> { "Email đã tồn tại" };

        _driver.Navigate().GoToUrl(_baseUrl + "/Auth/Register");
        Thread.Sleep(500);

        _driver.FindElement(By.Id("Email")).SendKeys(testData.Email);
        _driver.FindElement(By.Id("FirstName")).SendKeys(testData.Ten);
        _driver.FindElement(By.Id("Username")).SendKeys(testData.TenNguoiDung);
        _driver.FindElement(By.Id("LastName")).SendKeys(testData.Ho);
        _driver.FindElement(By.Id("Password")).SendKeys(testData.MatKhau);
        _driver.FindElement(By.Id("PhoneNumber")).SendKeys(testData.SDT);
        _driver.FindElement(By.Id("ConfirmPassword")).SendKeys(testData.XacNhanMatKhau);
        _driver.FindElement(By.Id("Address")).SendKeys(testData.DiaChi);
        Thread.Sleep(500);

        _driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();

        var errorContainer = _wait.Until(d => d.FindElement(By.ClassName("validation-summary-errors")));
        var errorElements = errorContainer.FindElements(By.TagName("li"));
        var actualErrors = errorElements.Select(e => e.Text).ToList();

        CollectionAssert.AreEquivalent(expectedErrors, actualErrors, "Các thông báo lỗi hiển thị không chính xác.");
    }

    [Test]
    public void TC03_DangNhapHeThong_ThanhCong()
    {
        string email = "User123@gmail.com";
        string pass = "Matkhau@123";

        _driver.Navigate().GoToUrl(_baseUrl + "/Auth/Login"); // <-- SỬA URL

        _driver.FindElement(By.Id("Email")).SendKeys(email); // <-- SỬA ID
        _driver.FindElement(By.Id("Password")).SendKeys(pass); // <-- SỬA ID

        _driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();

        _wait.Until(d => d.Url == _baseUrl || d.Url == _baseUrl + "/");
    }

    [Test]
    public void TC04_DangNhapHeThong_SaiMatKhau()
    {
        // Arrange
        string email = "Email@123";
        string saiPass = "12345678";

        var expectedErrors = new List<string>
    {
        "Sai email hoặc mật khẩu"
    };

        _driver.Navigate().GoToUrl(_baseUrl + "/Auth/Login");
        _driver.FindElement(By.Id("Email")).SendKeys(email);
        _driver.FindElement(By.Id("Password")).SendKeys(saiPass);

        _driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();

        var errorContainer = _wait.Until(d => d.FindElement(By.ClassName("validation-summary-errors")));

        var errorElements = errorContainer.FindElements(By.TagName("li"));

        var actualErrors = errorElements.Select(e => e.Text).ToList();

        CollectionAssert.AreEquivalent(expectedErrors, actualErrors, "Thông báo lỗi 'Sai email hoặc mật khẩu' hiển thị không chính xác.");
    }

    [Test]
    public void TC05_HienThiDanhSachSanPham()
    {
        _driver.Navigate().GoToUrl(_baseUrl);

        var products = _wait.Until(d => d.FindElements(By.ClassName("card-img-top")));

        Assert.That(products.Count, Is.GreaterThan(0), "Không có sản phẩm nào được hiển thị trên trang chủ.");
    }

    [Test]
    public void TC07_ThemSanPhamVaoGio()
    {
        Helper_Login("User123@gmail.com", "Matkhau@123");

        _driver.Navigate().GoToUrl(_baseUrl);

        var addButton = _wait.Until(d => d.FindElement(By.CssSelector(".btn.btn-primary")));
        //addButton.Click();
        IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;
        js.ExecuteScript("arguments[0].click();", addButton);


        _driver.Navigate().GoToUrl(_baseUrl + "/Cart");

        var cartItems = _wait.Until(d => d.FindElements(By.CssSelector(".cart-items.mb-4")));

        Assert.That(cartItems.Count, Is.GreaterThan(0), "Sản phẩm không được thêm vào giỏ hàng.");

    }

    [Test]
    public void TC08_XoaSanPhamTrongGio()
    {
        Helper_Login("User123@gmail.com", "Matkhau@123");
        Helper_ThemSanPhamVaoGio();
        _driver.Navigate().GoToUrl(_baseUrl + "/Cart");

        var deleteButton = _wait.Until(d => d.FindElement(By.CssSelector(".btn.btn-sm.btn-outline-danger")));
        deleteButton.Click();

        _wait.Until(d => d.FindElements(By.CssSelector(".cart-items.mb-4")).Count == 0);

        var cartItems = _driver.FindElements(By.CssSelector(".cart-items.mb-4"));

        Assert.That(cartItems.Count, Is.EqualTo(0), "Sản phẩm không được xóa khỏi giỏ hàng.");
    }

    [Test]
    public void TC09_TangSoLuongSanPham()
    {
        // Arrange
        Helper_Login("User123@gmail.com", "Matkhau@123");
        Helper_ThemSanPhamVaoGio();
        _driver.Navigate().GoToUrl(_baseUrl + "/Cart");

        string selectorNutCong = ".btn.btn-outline-secondary[value='2']";
        var increaseButton = _wait.Until(d => d.FindElement(By.CssSelector(selectorNutCong)));
        increaseButton.Click();

        Thread.Sleep(500);
        string selectorOsoLuong = ".form-control.text-center";

        _wait.Until(d => d.FindElement(By.CssSelector(selectorOsoLuong)).GetAttribute("value") == "2");

        var newQuantity = _driver.FindElement(By.CssSelector(selectorOsoLuong)).GetAttribute("value");
        Assert.That(newQuantity, Is.EqualTo("2"), "Số lượng sản phẩm không được cập nhật.");
    }

    [Test]
    public void TC10_TinhTongTienGioHang()
    {
        Helper_Login("User123@gmail.com", "Matkhau@123");
        Helper_ThemSanPhamVaoGio();
        _driver.Navigate().GoToUrl(_baseUrl + "/Cart");

        string selectorNutCong = ".btn.btn-outline-secondary[value='2']";
        var increaseButton = _wait.Until(d => d.FindElement(By.CssSelector(selectorNutCong)));

        increaseButton.Click();

        string selectorTongTien = ".card-body .d-flex.justify-content-between.align-items-center .mb-0";

        var totalText = _wait.Until(d => d.FindElement(By.CssSelector(selectorTongTien))).Text;

        Assert.That(totalText, Does.Contain("59,980.0đ"), "Tổng tiền hiển thị không đúng.");
    }

    [Test]
    public void TC12_Admin_CapNhatTrangThaiDonHang()
    {
        // Arrange
        Helper_Login("admin@qlda.com", "123456");
        _driver.Navigate().GoToUrl(_baseUrl + "/Admin/Orders");


        var firstOrderRow = _wait.Until(d => d.FindElements(By.ClassName("table"))).First();

        var editLink = firstOrderRow.FindElement(By.LinkText("Chỉnh"));
        editLink.Click();

        var statusSelect = _wait.Until(d => d.FindElement(By.Id("Status")));

        var selectElement = new SelectElement(statusSelect);
        selectElement.SelectByText("Đang giao");

        var saveButton = _wait.Until(d => d.FindElement(By.ClassName("btn-primary"))); // Ví dụ class nút Lưu
        // 5. Nhấn nút "Lưu"
        saveButton.Click();

        _wait.Until(d => d.Url.Contains("/Admin/Orders"));

        var firstRowAfterRefresh = _wait.Until(d => d.FindElements(By.ClassName("table"))).First();

        var allCellsInRow = firstRowAfterRefresh.FindElements(By.TagName("td"));

        var firstRowStatusText = allCellsInRow[3].Text;

        Assert.That(firstRowStatusText, Is.EqualTo("Đang giao"), "Trạng thái đơn hàng cập nhật không thành công.");
    }

    [Test]
    public void TC13_ThemComboVaoGio()
    {
        // Arrange
        Helper_Login("User123@gmail.com", "Matkhau@123");
        _driver.Navigate().GoToUrl(_baseUrl);

        var addComboButton = _wait.Until(d => d.FindElement(By.CssSelector(".btn.btn-primary.w-100")));
        //addComboButton.Click();
        IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;
        js.ExecuteScript("arguments[0].click();", addComboButton);

        _driver.Navigate().GoToUrl(_baseUrl + "/Cart");

        // Assert
        // !!! THAY CLASS
        var cartItemNames = _driver.FindElements(By.ClassName("mb-0"));
        bool comboInCart = cartItemNames.Any(item => item.Text.Contains("Cơm gà kèm với gà giòn"));
        Assert.That(comboInCart, Is.True, "Combo 'Cơm gà kèm với gà giòn' không được thêm vào giỏ hàng.");
    }

    [Test]
    public void TC14_DangNhapHeThong_SaiEmail()
    {
        // Arrange
        string saiEmail = "SaiEmail@123";
        string pass = "Passvord@123";

        // Act
        var expectedErrors = new List<string>
    {
        "Sai email hoặc mật khẩu"
    };

        _driver.Navigate().GoToUrl(_baseUrl + "/Auth/Login");
        _driver.FindElement(By.Id("Email")).SendKeys(saiEmail);
        _driver.FindElement(By.Id("Password")).SendKeys(pass);

        _driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();

        var errorContainer = _wait.Until(d => d.FindElement(By.ClassName("validation-summary-errors")));

        var errorElements = errorContainer.FindElements(By.TagName("li"));

        var actualErrors = errorElements.Select(e => e.Text).ToList();

        CollectionAssert.AreEquivalent(expectedErrors, actualErrors, "Thông báo lỗi 'Sai email hoặc mật khẩu' hiển thị không chính xác.");
    }


    // --- CÁC HÀM HỖ TRỢ (HELPER) ---

    private void Helper_Login(string email, string password)
    {
        _driver.Navigate().GoToUrl(_baseUrl + "/Auth/Login");
        _wait.Until(d => d.FindElement(By.Id("Email"))).SendKeys(email);
        _driver.FindElement(By.Id("Password")).SendKeys(password);
        _driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();

        _wait.Until(d => d.Url == _baseUrl + "/");
    }

    private void Helper_ThemSanPhamVaoGio(string productId = null!)
    {
        _driver.Navigate().GoToUrl(_baseUrl);
        IWebElement addButton;
        if (string.IsNullOrEmpty(productId))
        {
            // SỬA LỖI 1: Dùng CssSelector
            addButton = _wait.Until(d => d.FindElement(By.CssSelector(".btn.btn-primary")));
            // Dùng JavaScript để click
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;
            js.ExecuteScript("arguments[0].click();", addButton);
        }
        else
        {
            // SỬA LỖI 2: Dùng cú pháp .btn.btn-primary
            addButton = _wait.Until(d => d.FindElement(By.CssSelector($"[data-product-id='{productId}'] .btn.btn-primary")));
            // Dùng JavaScript để click
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;
            js.ExecuteScript("arguments[0].click();", addButton);
        }
        //addButton.Click();

        System.Threading.Thread.Sleep(500); // Tạm chấp nhận, lý tưởng nên wait
    }
}