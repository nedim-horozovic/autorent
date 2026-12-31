class RevenueReport {
  int year;
  int month;
  String currency;
  double totalRevenue;
  List<RevenueWeek> weeks;

  RevenueReport({
    required this.year,
    required this.month,
    required this.currency,
    required this.totalRevenue,
    required this.weeks,
  });

  factory RevenueReport.fromJson(Map<String, dynamic> json) {
    return RevenueReport(
      year: json['year'] as int? ?? 0,
      month: json['month'] as int? ?? 0,
      currency: json['currency'] as String? ?? 'EUR',
      totalRevenue: (json['totalRevenue'] as num?)?.toDouble() ?? 0,
      weeks: (json['weeks'] as List<dynamic>? ?? [])
          .map((item) => RevenueWeek.fromJson(item as Map<String, dynamic>))
          .toList(),
    );
  }
}

class RevenueWeek {
  String label;
  double revenue;

  RevenueWeek({
    required this.label,
    required this.revenue,
  });

  factory RevenueWeek.fromJson(Map<String, dynamic> json) {
    return RevenueWeek(
      label: json['label'] as String? ?? '',
      revenue: (json['revenue'] as num?)?.toDouble() ?? 0,
    );
  }
}
