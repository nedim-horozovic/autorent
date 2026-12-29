import 'package:autorent_desktop/models/review.dart';
import 'package:autorent_desktop/providers/base_provider.dart';

class ReviewProvider extends BaseProvider<Review> {
  ReviewProvider() : super('Reviews');

  @override
  Review fromJson(data) {
    return Review.fromJson(data as Map<String, dynamic>);
  }
}
