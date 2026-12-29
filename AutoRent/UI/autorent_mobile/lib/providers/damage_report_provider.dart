import 'dart:convert';

import 'package:autorent_mobile/models/damage_report.dart';
import 'package:autorent_mobile/providers/auth_provider.dart';
import 'package:autorent_mobile/utils/api_client_exception.dart';
import 'package:autorent_mobile/utils/api_config.dart';
import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;

class DamageReportProvider with ChangeNotifier {
  Future<List<DamageReport>> getMine() async {
    final uri = Uri.parse('${ApiConfig.resourceBaseUrl}DamageReports/mine');
    final response = await http.get(uri, headers: _headers());
    _validate(response);
    final data = jsonDecode(response.body) as List<dynamic>;
    return data
        .map((item) => DamageReport.fromJson(item as Map<String, dynamic>))
        .toList();
  }

  Future<DamageReport> getById(int id) async {
    final uri = Uri.parse('${ApiConfig.resourceBaseUrl}DamageReports/$id');
    final response = await http.get(uri, headers: _headers());
    _validate(response);
    return DamageReport.fromJson(jsonDecode(response.body) as Map<String, dynamic>);
  }

  Future<DamageReport> create({
    required int reservationId,
    required String type,
    required String description,
  }) async {
    final uri = Uri.parse('${ApiConfig.resourceBaseUrl}DamageReports');
    final response = await http.post(
      uri,
      headers: _headers(),
      body: jsonEncode({
        'reservationId': reservationId,
        'type': type,
        'description': description,
      }),
    );
    _validate(response);
    return DamageReport.fromJson(jsonDecode(response.body) as Map<String, dynamic>);
  }

  Future<DamageReportPhoto> getPhoto(int reportId, int photoId) async {
    final uri = Uri.parse(
      '${ApiConfig.resourceBaseUrl}DamageReports/$reportId/photos/$photoId',
    );
    final response = await http.get(uri, headers: _headers());
    _validate(response);
    return DamageReportPhoto.fromJson(
      jsonDecode(response.body) as Map<String, dynamic>,
    );
  }

  Future<void> uploadPhoto({
    required int reportId,
    required String fileName,
    required List<int> bytes,
  }) async {
    final uri = Uri.parse(
      '${ApiConfig.resourceBaseUrl}DamageReports/$reportId/photos',
    );
    final boundary = 'autorent-${DateTime.now().millisecondsSinceEpoch}';
    final contentType = _contentTypeFor(fileName);
    final body = <int>[
      ...utf8.encode(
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
    _validate(response);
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

  Map<String, String> _headers() {
    return {
      'Content-Type': 'application/json',
      'Authorization': 'Bearer ${AuthProvider.accesstoken ?? ''}',
    };
  }

  void _validate(http.Response response) {
    if (response.statusCode < 299) {
      return;
    }
    if (response.statusCode == 401) {
      AuthProvider.expireSession();
      throw ApiClientException(
        'Your session has expired. Please sign in again.',
      );
    }

    final parsed = ApiErrorParser.messageFromBody(response.body);
    if (response.statusCode >= 500) {
      throw ApiClientException(
        parsed ?? 'Server error. Please try again later.',
      );
    }

    throw ApiClientException(
      parsed ?? 'Request could not be completed. Please try again.',
    );
  }
}
