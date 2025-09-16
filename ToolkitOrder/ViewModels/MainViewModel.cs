using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToolkitOrder.ViewModels
{
    // ===== 샘플 모델 =====
    public class Order
    {
        public int Id { get; init; }
        public string Customer { get; init; } = "";
        public DateTime Date { get; init; }
        public decimal Total { get; init; }
    }

    // ===== 샘플 서비스 =====
    public interface IOrderService
    {
        ReadOnlyObservableCollection<Order> GetAll();
    }
    public sealed class InMemoryOrderService : IOrderService
    {
        private readonly ReadOnlyObservableCollection<Order> _orders;
        public InMemoryOrderService()
        {
            var col = new ObservableCollection<Order>
        {
            new() { Id = 101, Customer = "Alice", Date = DateTime.Today.AddDays(-2), Total = 125000m },
            new() { Id = 102, Customer = "Bob",   Date = DateTime.Today.AddDays(-1), Total =  89000m },
            new() { Id = 103, Customer = "Choi",  Date = DateTime.Today,            Total = 152500m },
        };
            _orders = new ReadOnlyObservableCollection<Order>(col);
        }
        public ReadOnlyObservableCollection<Order> GetAll() => _orders;
    }

    // ===== 리스트 VM =====
    public partial class OrderListViewModel : ObservableObject
    {
        private readonly IOrderService _svc;

        public ReadOnlyObservableCollection<Order> Orders { get; }

        [ObservableProperty]
        private Order? _selectedOrder;

        public OrderListViewModel(IOrderService svc)
        {
            _svc = svc;
            Orders = _svc.GetAll();
        }
    }

    // ===== 디테일 VM =====
    public partial class OrderDetailViewModel : ObservableObject
    {
        [ObservableProperty] private Order? _current;

        [ObservableProperty] private bool _hasSelection;

        partial void OnCurrentChanged(Order? value)
            => HasSelection = value is not null;

        // 예: 디테일 액션
        [RelayCommand(CanExecute = nameof(HasSelection))]
        private void Print()
        {
            // 샘플: 실제로는 프린트/익스포트/편집 등
            System.Diagnostics.Debug.WriteLine($"Print Order #{Current?.Id}");
        }
    }

    // ===== 메인 VM =====
    public partial class MainViewModel : ObservableObject
    {
        public OrderListViewModel ListVM { get; }
        public OrderDetailViewModel DetailVM { get; }

        public MainViewModel(OrderListViewModel listVM, OrderDetailViewModel detailVM)
        {
            ListVM = listVM;
            DetailVM = detailVM;

            // 리스트의 선택 변경을 감지하여 디테일에 반영
            ListVM.PropertyChanged += OnListPropertyChanged;
            // 초기값도 동기화(앱 시작 시 첫 항목 표시 원하면 아래 주석 해제)
            // DetailVM.Current = ListVM.SelectedOrder ?? ListVM.Orders.FirstOrDefault();
        }

        private void OnListPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(OrderListViewModel.SelectedOrder))
            {
                DetailVM.Current = ListVM.SelectedOrder;
                DetailVM.PrintCommand.NotifyCanExecuteChanged();
            }
        }
    }
}
