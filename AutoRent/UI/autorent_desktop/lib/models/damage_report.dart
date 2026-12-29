class DamageReportPhoto {
  int? id;
  int? damageReportId;
  String? fileName;
  String? contentType;
  String? base64Content;

  DamageReportPhoto({
    this.id,
    this.damageReportId,
    this.fileName,
    this.contentType,
    this.base64Content,
  });

  factory DamageReportPhoto.fromJson(Map<String, dynamic> json) {
    return DamageReportPhoto(
      id: json['id'] as int?,
      damageReportId: json['damageReportId'] as int?,
      fileName: json['fileName'] as String?,
      contentType: json['contentType'] as String?,
      base64Content: json['base64Content'] as String?,
    );
  }
}

class DamageReport {
  int? id;
  int? userId;
  String? userFullName;
  int? reservationId;
  int? vehicleId;
  String? vehicleName;
  String? type;
  String? description;
  String? status;
  String? createdAt;
  String? updatedAt;
  int? assignedToUserId;
  String? assignedToUserName;
  int? photoCount;
  List<DamageReportPhoto>? photos;

  DamageReport({
    this.id,
    this.userId,
    this.userFullName,
    this.reservationId,
    this.vehicleId,
    this.vehicleName,
    this.type,
    this.description,
    this.status,
    this.createdAt,
    this.updatedAt,
    this.assignedToUserId,
    this.assignedToUserName,
    this.photoCount,
    this.photos,
  });

  factory DamageReport.fromJson(Map<String, dynamic> json) {
    return DamageReport(
      id: json['id'] as int?,
      userId: json['userId'] as int?,
      userFullName: json['userFullName'] as String?,
      reservationId: json['reservationId'] as int?,
      vehicleId: json['vehicleId'] as int?,
      vehicleName: json['vehicleName'] as String?,
      type: json['type'] as String?,
      description: json['description'] as String?,
      status: json['status'] as String?,
      createdAt: json['createdAt'] as String?,
      updatedAt: json['updatedAt'] as String?,
      assignedToUserId: json['assignedToUserId'] as int?,
      assignedToUserName: json['assignedToUserName'] as String?,
      photoCount: json['photoCount'] as int?,
      photos: (json['photos'] as List<dynamic>?)
          ?.map(
            (item) => DamageReportPhoto.fromJson(item as Map<String, dynamic>),
          )
          .toList(),
    );
  }
}
