using CommunityToolkit.Mvvm.ComponentModel;

namespace ProjectOS.Desktop;

public sealed partial class ShellViewModel : ObservableObject
{
    [ObservableProperty]
    private string status = "Project OS đang chạy. Đóng cửa sổ để giữ ứng dụng trong khay hệ thống.";

    public void ReportActivationUnavailable()
    {
        Status = "Không thể nhận yêu cầu mở từ phiên thứ hai. Dùng biểu tượng Project OS trong khay để mở cửa sổ.";
    }
}
