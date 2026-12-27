import 'package:json_annotation/json_annotation.dart';

part 'transmission_type.g.dart';

@JsonSerializable()
class TransmissionType {
  final int? id;
  final String? name;
  final bool? isActive;

  TransmissionType({
    this.id,
    this.name,
    this.isActive,
  });

  factory TransmissionType.fromJson(Map<String, dynamic> json) =>
      _$TransmissionTypeFromJson(json);

  Map<String, dynamic> toJson() => _$TransmissionTypeToJson(this);
}
