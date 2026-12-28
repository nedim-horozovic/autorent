import 'package:autorent_mobile/models/reservation_status_history.dart';

class Reservation {
  int? id;
  int? userId;
  String? userFullName;
  int? vehicleId;
  String? vehicleName;
  int? pickupLocationId;
  String? pickupLocationName;
  String? startAt;
  String? endAt;
  double? dailyPrice;
  int? rentalDays;
  double? totalPrice;
  String? currency;
  String? status;
  bool? isPaid;
  String? createdAt;
  List<ReservationStatusHistory>? statusHistory;

  Reservation({
    this.id,
    this.userId,
    this.userFullName,
    this.vehicleId,
    this.vehicleName,
    this.pickupLocationId,
    this.pickupLocationName,
    this.startAt,
    this.endAt,
    this.dailyPrice,
    this.rentalDays,
    this.totalPrice,
    this.currency,
    this.status,
    this.isPaid,
    this.createdAt,
    this.statusHistory,
  });

  factory Reservation.fromJson(Map<String, dynamic> json) {
    return Reservation(
      id: json['id'] as int?,
      userId: json['userId'] as int?,
      userFullName: json['userFullName'] as String?,
      vehicleId: json['vehicleId'] as int?,
      vehicleName: json['vehicleName'] as String?,
      pickupLocationId: json['pickupLocationId'] as int?,
      pickupLocationName: json['pickupLocationName'] as String?,
      startAt: json['startAt'] as String?,
      endAt: json['endAt'] as String?,
      dailyPrice: (json['dailyPrice'] as num?)?.toDouble(),
      rentalDays: json['rentalDays'] as int?,
      totalPrice: (json['totalPrice'] as num?)?.toDouble(),
      currency: json['currency'] as String?,
      status: json['status'] as String?,
      isPaid: json['isPaid'] as bool? ?? false,
      createdAt: json['createdAt'] as String?,
      statusHistory: (json['statusHistory'] as List<dynamic>?)
          ?.map(
            (item) => ReservationStatusHistory.fromJson(
              item as Map<String, dynamic>,
            ),
          )
          .toList(),
    );
  }
}

class ReservationQuote {
  int? vehicleId;
  String? vehicleName;
  double? dailyPrice;
  int? rentalDays;
  double? totalPrice;
  String? currency;

  ReservationQuote({
    this.vehicleId,
    this.vehicleName,
    this.dailyPrice,
    this.rentalDays,
    this.totalPrice,
    this.currency,
  });

  factory ReservationQuote.fromJson(Map<String, dynamic> json) {
    return ReservationQuote(
      vehicleId: json['vehicleId'] as int?,
      vehicleName: json['vehicleName'] as String?,
      dailyPrice: (json['dailyPrice'] as num?)?.toDouble(),
      rentalDays: json['rentalDays'] as int?,
      totalPrice: (json['totalPrice'] as num?)?.toDouble(),
      currency: json['currency'] as String?,
    );
  }
}
