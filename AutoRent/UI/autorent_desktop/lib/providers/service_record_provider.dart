import 'dart:convert';

import 'package:autorent_desktop/models/service_record.dart';
import 'package:autorent_desktop/providers/base_provider.dart';
import 'package:autorent_desktop/utils/api_config.dart';
import 'package:http/http.dart' as http;

class ServiceRecordProvider extends BaseProvider<ServiceRecord> {
  ServiceRecordProvider() : super('ServiceRecords');

  @override
  ServiceRecord fromJson(data) {
    return ServiceRecord.fromJson(data as Map<String, dynamic>);
  }

  Future<ServiceRecord> complete(int id) async {
    final uri =
        Uri.parse('${ApiConfig.resourceBaseUrl}ServiceRecords/$id/complete');
    final response = await http.post(
      uri,
      headers: createHeaders(),
      body: jsonEncode({}),
    );
    validateResponse(response);
    return ServiceRecord.fromJson(
      jsonDecode(response.body) as Map<String, dynamic>,
    );
  }
}
