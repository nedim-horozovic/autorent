class Review {
  int? id;
  int? userId;
  String? userFullName;
  int? reservationId;
  int? vehicleId;
  String? vehicleName;
  int? rating;
  String? comment;
  String? createdAt;

  Review({
    this.id,
    this.userId,
    this.userFullName,
    this.reservationId,
    this.vehicleId,
    this.vehicleName,
    this.rating,
    this.comment,
    this.createdAt,
  });

  factory Review.fromJson(Map<String, dynamic> json) {
    return Review(
      id: json['id'] as int?,
      userId: json['userId'] as int?,
      userFullName: json['userFullName'] as String?,
      reservationId: json['reservationId'] as int?,
      vehicleId: json['vehicleId'] as int?,
      vehicleName: json['vehicleName'] as String?,
      rating: json['rating'] as int?,
      comment: json['comment'] as String?,
      createdAt: json['createdAt'] as String?,
    );
  }
}

class ReviewEligible {
  int? reservationId;
  int? vehicleId;
  String? vehicleName;
  String? endAt;

  ReviewEligible({
    this.reservationId,
    this.vehicleId,
    this.vehicleName,
    this.endAt,
  });

  factory ReviewEligible.fromJson(Map<String, dynamic> json) {
    return ReviewEligible(
      reservationId: json['reservationId'] as int?,
      vehicleId: json['vehicleId'] as int?,
      vehicleName: json['vehicleName'] as String?,
      endAt: json['endAt'] as String?,
    );
  }
}
