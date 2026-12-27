import 'dart:convert';

import 'package:autorent_desktop/models/vehicle.dart';
import 'package:autorent_desktop/models/vehicle_image.dart';
import 'package:autorent_desktop/providers/auth_provider.dart';
import 'package:autorent_desktop/providers/base_provider.dart';
import 'package:autorent_desktop/utils/api_config.dart';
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

  Future<VehicleImage> uploadImage({
    required int vehicleId,
    required String fileName,
    required List<int> bytes,
    bool isPrimary = false,
  }) async {
    final uri = Uri.parse(
      '${ApiConfig.resourceBaseUrl}Vehicles/$vehicleId/images',
    );
    final boundary = 'autorent-${DateTime.now().millisecondsSinceEpoch}';
    final contentType = _contentTypeFor(fileName);
    final body = <int>[
      ...utf8.encode(
        '--$boundary\r\n'
        'Content-Disposition: form-data; name="isPrimary"\r\n\r\n'
        '$isPrimary\r\n'
        '--$boundary\r\n'
        'Content-Disposition: form-data; name="file"; filename="$fileName"\r\n'
        'Content-Type: $contentType\r\n\r\n',
      ),
      ...bytes,
      ...utf8.encode('\r\n--$boundary--\r\n'),
    ];

    final response = await http.post(
      uri,
      headers: {
        'Authorization': 'Bearer ${AuthProvider.accesstoken ?? ''}',
        'Content-Type': 'multipart/form-data; boundary=$boundary',
      },
      body: body,
    );
    validateResponse(response);
    return VehicleImage.fromJson(jsonDecode(response.body));
  }

  Future<void> deleteImage(int vehicleId, int imageId) async {
    final uri = Uri.parse(
      '${ApiConfig.resourceBaseUrl}Vehicles/$vehicleId/images/$imageId',
    );
    final response = await http.delete(uri, headers: createHeaders());
    validateResponse(response);
    _imageCache.remove('$vehicleId-$imageId');
  }

  String _contentTypeFor(String fileName) {
    final lower = fileName.toLowerCase();
    if (lower.endsWith('.png')) {
      return 'image/png';
    }
    if (lower.endsWith('.webp')) {
      return 'image/webp';
    }
    return 'image/jpeg';
  }
}
