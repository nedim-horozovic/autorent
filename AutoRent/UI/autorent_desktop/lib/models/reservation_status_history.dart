class ReservationStatusHistory {
  int? id;
  String? fromStatus;
  String? toStatus;
  int? changedByUserId;
  String? changedByUserName;
  String? changedAt;
  String? reason;

  ReservationStatusHistory({
    this.id,
    this.fromStatus,
    this.toStatus,
    this.changedByUserId,
    this.changedByUserName,
    this.changedAt,
    this.reason,
  });

  factory ReservationStatusHistory.fromJson(Map<String, dynamic> json) {
    return ReservationStatusHistory(
      id: json['id'] as int?,
      fromStatus: json['fromStatus'] as String?,
      toStatus: json['toStatus'] as String?,
      changedByUserId: json['changedByUserId'] as int?,
      changedByUserName: json['changedByUserName'] as String?,
      changedAt: json['changedAt'] as String?,
      reason: json['reason'] as String?,
    );
  }
}
