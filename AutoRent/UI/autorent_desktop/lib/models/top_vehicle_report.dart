class TopVehicleReport {
  int year;
  int month;
  String currency;
  List<TopVehicleItem> items;

  TopVehicleReport({
    required this.year,
    required this.month,
    required this.currency,
    required this.items,
  });

  factory TopVehicleReport.fromJson(Map<String, dynamic> json) {
    return TopVehicleReport(
      year: json['year'] as int? ?? 0,
      month: json['month'] as int? ?? 0,
      currency: json['currency'] as String? ?? 'EUR',
      items: (json['items'] as List<dynamic>? ?? [])
          .map((item) => TopVehicleItem.fromJson(item as Map<String, dynamic>))
          .toList(),
    );
  }
}

class TopVehicleItem {
  int vehicleId;
  String vehicleName;
  int reservationCount;
  double revenue;

  TopVehicleItem({
    required this.vehicleId,
    required this.vehicleName,
    required this.reservationCount,
    required this.revenue,
  });

  factory TopVehicleItem.fromJson(Map<String, dynamic> json) {
    return TopVehicleItem(
      vehicleId: json['vehicleId'] as int? ?? 0,
      vehicleName: json['vehicleName'] as String? ?? '',
      reservationCount: json['reservationCount'] as int? ?? 0,
      revenue: (json['revenue'] as num?)?.toDouble() ?? 0,
    );
  }
}
