import 'dart:convert';

import 'package:autorent_mobile/providers/auth_provider.dart';
import 'package:autorent_mobile/utils/api_client_exception.dart';
import 'package:autorent_mobile/utils/api_config.dart';
import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;

class RecommendationSignalProvider with ChangeNotifier {
  Future<void> recordSearch(String searchText) async {
    await _post({
      'signalType': 'Search',
      'searchText': searchText,
    });
  }

  Future<void> recordCategoryView(int categoryId) async {
    await _post({
      'signalType': 'CategoryView',
      'categoryId': categoryId,
    });
  }

  Future<void> _post(Map<String, dynamic> body) async {
    final uri = Uri.parse('${ApiConfig.resourceBaseUrl}RecommendationSignals');
    final response = await http.post(
      uri,
      headers: {
        'Content-Type': 'application/json',
        'Authorization': 'Bearer ${AuthProvider.accesstoken ?? ''}',
      },
      body: jsonEncode(body),
    );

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
    throw ApiClientException(
      parsed ?? 'Request could not be completed. Please try again.',
    );
  }
}
