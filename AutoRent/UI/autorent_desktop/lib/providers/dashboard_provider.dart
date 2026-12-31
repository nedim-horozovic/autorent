import 'dart:convert';

import 'package:autorent_desktop/models/dashboard.dart';
import 'package:autorent_desktop/providers/auth_provider.dart';
import 'package:autorent_desktop/utils/api_client_exception.dart';
import 'package:autorent_desktop/utils/api_config.dart';
import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;

class DashboardProvider with ChangeNotifier {
  Future<Dashboard> getDashboard() async {
    final uri = Uri.parse('${ApiConfig.resourceBaseUrl}Dashboard');
    final response = await http.get(uri, headers: _headers());
    _validate(response);
    return Dashboard.fromJson(jsonDecode(response.body) as Map<String, dynamic>);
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
      throw ApiClientException(
        'Your session has expired. Please sign in again.',
      );
    }

    final parsed = ApiErrorParser.messageFromBody(response.body);
    throw ApiClientException(
      parsed ?? 'Request could not be completed. Please try again.',
    );
  }
}
