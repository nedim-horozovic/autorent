import 'dart:convert';

import 'package:autorent_mobile/models/app_notification.dart';
import 'package:autorent_mobile/providers/auth_provider.dart';
import 'package:autorent_mobile/utils/api_client_exception.dart';
import 'package:autorent_mobile/utils/api_config.dart';
import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;

class NotificationProvider with ChangeNotifier {
  Future<List<AppNotification>> getMine() async {
    final uri = Uri.parse('${ApiConfig.resourceBaseUrl}Notifications/mine');
    final response = await http.get(uri, headers: _headers());
    _validate(response);
    final data = jsonDecode(response.body) as List<dynamic>;
    return data
        .map((item) => AppNotification.fromJson(item as Map<String, dynamic>))
        .toList();
  }

  Future<AppNotification> markRead(int id) async {
    final uri = Uri.parse('${ApiConfig.resourceBaseUrl}Notifications/$id/read');
    final response = await http.post(
      uri,
      headers: _headers(),
      body: jsonEncode({}),
    );
    _validate(response);
    return AppNotification.fromJson(
      jsonDecode(response.body) as Map<String, dynamic>,
    );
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
