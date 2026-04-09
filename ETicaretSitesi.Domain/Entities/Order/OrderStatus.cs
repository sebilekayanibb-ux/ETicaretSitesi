namespace ETicaretSitesi.Domain.Entities.Order
{
    // Sipariş yaşam döngüsünün tüm durumlarını tanımlar
    public enum OrderStatus
    {
        OrderReceived = 0,    // Siparişiniz Alındı
        BeingPrepared = 1,    // Hazırlanıyor
        Packaged = 2,         // Paketlendi
        InShipment = 3,       // Kargoda
        Delivered = 4,        // Teslim Edildi
        Cancelled = 5         // İptal Edildi
    }
}
