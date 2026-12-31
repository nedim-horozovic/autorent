class Dashboard {
  int totalVehicles;
  int availableVehicles;
  int activeReservations;
  int pickupsThisWeek;
  double monthRevenue;
  String currency;
  int openReports;
  List<DashboardDay> weekDays;
  List<DashboardAttention> attentionItems;

  Dashboard({
    required this.totalVehicles,
    required this.availableVehicles,
    required this.activeReservations,
    required this.pickupsThisWeek,
    required this.monthRevenue,
    required this.currency,
    required this.openReports,
    required this.weekDays,
    required this.attentionItems,
  });

  factory Dashboard.fromJson(Map<String, dynamic> json) {
    return Dashboard(
      totalVehicles: json['totalVehicles'] as int? ?? 0,
      availableVehicles: json['availableVehicles'] as int? ?? 0,
      activeReservations: json['activeReservations'] as int? ?? 0,
      pickupsThisWeek: json['pickupsThisWeek'] as int? ?? 0,
      monthRevenue: (json['monthRevenue'] as num?)?.toDouble() ?? 0,
      currency: json['currency'] as String? ?? 'EUR',
      openReports: json['openReports'] as int? ?? 0,
      weekDays: (json['weekDays'] as List<dynamic>? ?? [])
          .map((item) => DashboardDay.fromJson(item as Map<String, dynamic>))
          .toList(),
      attentionItems: (json['attentionItems'] as List<dynamic>? ?? [])
          .map((item) => DashboardAttention.fromJson(item as Map<String, dynamic>))
          .toList(),
    );
  }
}

class DashboardDay {
  String label;
  int reservationCount;

  DashboardDay({
    required this.label,
    required this.reservationCount,
  });

  factory DashboardDay.fromJson(Map<String, dynamic> json) {
    return DashboardDay(
      label: json['label'] as String? ?? '',
      reservationCount: json['reservationCount'] as int? ?? 0,
    );
  }
}

class DashboardAttention {
  String type;
  int id;
  int? relatedId;
  String title;
  String subtitle;

  DashboardAttention({
    required this.type,
    required this.id,
    this.relatedId,
    required this.title,
    required this.subtitle,
  });

  factory DashboardAttention.fromJson(Map<String, dynamic> json) {
    return DashboardAttention(
      type: json['type'] as String? ?? '',
      id: json['id'] as int? ?? 0,
      relatedId: json['relatedId'] as int?,
      title: json['title'] as String? ?? '',
      subtitle: json['subtitle'] as String? ?? '',
    );
  }
}
