class VehicleRecommendation {
  int? vehicleId;
  String? vehicleName;
  int? categoryId;
  String? categoryName;
  double? dailyPrice;
  String? currency;
  String? status;
  int? primaryImageId;
  double? score;
  String? strategy;
  String? reason;

  VehicleRecommendation({
    this.vehicleId,
    this.vehicleName,
    this.categoryId,
    this.categoryName,
    this.dailyPrice,
    this.currency,
    this.status,
    this.primaryImageId,
    this.score,
    this.strategy,
    this.reason,
  });

  factory VehicleRecommendation.fromJson(Map<String, dynamic> json) {
    return VehicleRecommendation(
      vehicleId: json['vehicleId'] as int?,
      vehicleName: json['vehicleName'] as String?,
      categoryId: json['categoryId'] as int?,
      categoryName: json['categoryName'] as String?,
      dailyPrice: (json['dailyPrice'] as num?)?.toDouble(),
      currency: json['currency'] as String?,
      status: json['status'] as String?,
      primaryImageId: json['primaryImageId'] as int?,
      score: (json['score'] as num?)?.toDouble(),
      strategy: json['strategy'] as String?,
      reason: json['reason'] as String?,
    );
  }
}
