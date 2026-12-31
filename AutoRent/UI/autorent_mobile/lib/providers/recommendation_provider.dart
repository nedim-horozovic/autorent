import 'dart:convert';

import 'package:autorent_mobile/models/vehicle_recommendation.dart';
import 'package:autorent_mobile/providers/auth_provider.dart';
import 'package:autorent_mobile/utils/api_client_exception.dart';
import 'package:autorent_mobile/utils/api_config.dart';
import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;

class RecommendationProvider with ChangeNotifier {
  Future<List<VehicleRecommendation>> getMine() async {
    final uri = Uri.parse('${ApiConfig.resourceBaseUrl}Recommendations');
    final response = await http.get(
      uri,
      headers: {
        'Content-Type': 'application/json',
        'Authorization': 'Bearer ${AuthProvider.accesstoken ?? ''}',
      },
    );

    if (response.statusCode >= 299) {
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

    final data = jsonDecode(response.body) as List<dynamic>;
    return data
        .map(
          (item) => VehicleRecommendation.fromJson(item as Map<String, dynamic>),
        )
        .toList();
  }
}
