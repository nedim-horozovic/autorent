import 'dart:convert';

import 'package:autorent_mobile/models/vehicle.dart';
import 'package:autorent_mobile/models/vehicle_image.dart';
import 'package:autorent_mobile/providers/base_provider.dart';
import 'package:autorent_mobile/utils/api_config.dart';
import 'package:http/http.dart' as http;

class VehicleProvider extends BaseProvider<Vehicle> {
  VehicleProvider() : super('Vehicles');

  final Map<String, String> _imageCache = {};

  @override
  Vehicle fromJson(data) {
    return Vehicle.fromJson(data);
  }

  Future<VehicleImage> getImage(int vehicleId, int imageId) async {
    final cacheKey = '$vehicleId-$imageId';
    final cached = _imageCache[cacheKey];
    if (cached != null) {
      return VehicleImage(
        id: imageId,
        vehicleId: vehicleId,
        base64Content: cached,
      );
    }

    final uri = Uri.parse(
      '${ApiConfig.resourceBaseUrl}Vehicles/$vehicleId/images/$imageId',
    );
    final response = await http.get(uri, headers: createHeaders());
    validateResponse(response);
    final image = VehicleImage.fromJson(jsonDecode(response.body));
    if (image.base64Content != null) {
      _imageCache[cacheKey] = image.base64Content!;
    }
    return image;
  }
}
