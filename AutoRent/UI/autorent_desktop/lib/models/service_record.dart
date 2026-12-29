class ServiceRecord {
  int? id;
  int? vehicleId;
  String? vehicleName;
  String? registrationNumber;
  String? serviceDate;
  String? description;
  String? status;
  String? createdAt;
  String? updatedAt;

  ServiceRecord({
    this.id,
    this.vehicleId,
    this.vehicleName,
    this.registrationNumber,
    this.serviceDate,
    this.description,
    this.status,
    this.createdAt,
    this.updatedAt,
  });

  factory ServiceRecord.fromJson(Map<String, dynamic> json) {
    return ServiceRecord(
      id: json['id'] as int?,
      vehicleId: json['vehicleId'] as int?,
      vehicleName: json['vehicleName'] as String?,
      registrationNumber: json['registrationNumber'] as String?,
      serviceDate: json['serviceDate'] as String?,
      description: json['description'] as String?,
      status: json['status'] as String?,
      createdAt: json['createdAt'] as String?,
      updatedAt: json['updatedAt'] as String?,
    );
  }
}
