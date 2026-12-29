import 'dart:convert';

import 'package:autorent_desktop/models/damage_report.dart';
import 'package:autorent_desktop/providers/base_provider.dart';
import 'package:autorent_desktop/utils/api_config.dart';
import 'package:http/http.dart' as http;

class DamageReportProvider extends BaseProvider<DamageReport> {
  DamageReportProvider() : super('DamageReports');

  @override
  DamageReport fromJson(data) {
    return DamageReport.fromJson(data as Map<String, dynamic>);
  }

  Future<DamageReport> start(int id) {
    return _postAction(id, 'start');
  }

  Future<DamageReport> resolve(int id) {
    return _postAction(id, 'resolve');
  }

  Future<DamageReport> assign(int id, {int? userId}) {
    return _postAction(id, 'assign', body: {'userId': userId});
  }

  Future<DamageReportPhoto> getPhoto(int reportId, int photoId) async {
    final uri = Uri.parse(
      '${ApiConfig.resourceBaseUrl}DamageReports/$reportId/photos/$photoId',
    );
    final response = await http.get(uri, headers: createHeaders());
    validateResponse(response);
    return DamageReportPhoto.fromJson(
      jsonDecode(response.body) as Map<String, dynamic>,
    );
  }

  Future<DamageReport> _postAction(
    int id,
    String action, {
    Map<String, dynamic>? body,
  }) async {
    final uri =
        Uri.parse('${ApiConfig.resourceBaseUrl}DamageReports/$id/$action');
    final response = await http.post(
      uri,
      headers: createHeaders(),
      body: jsonEncode(body ?? {}),
    );
    validateResponse(response);
    return DamageReport.fromJson(jsonDecode(response.body) as Map<String, dynamic>);
  }
}
