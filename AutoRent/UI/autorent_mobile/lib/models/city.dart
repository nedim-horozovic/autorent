import 'package:json_annotation/json_annotation.dart';

part 'city.g.dart';

@JsonSerializable()
class City {
  final int? id;
  final String? name;
  final int? countryId;
  final String? countryName;
  final bool? isActive;

  City({
    this.id,
    this.name,
    this.countryId,
    this.countryName,
    this.isActive,
  });

  factory City.fromJson(Map<String, dynamic> json) => _$CityFromJson(json);

  Map<String, dynamic> toJson() => _$CityToJson(this);
}
