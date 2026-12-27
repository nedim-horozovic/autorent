import 'package:autorent_desktop/models/transmission_type.dart';
import 'package:autorent_desktop/providers/base_provider.dart';

class TransmissionTypeProvider extends BaseProvider<TransmissionType> {
  TransmissionTypeProvider() : super("TransmissionTypes");

  @override
  TransmissionType fromJson(data) {
    return TransmissionType.fromJson(data);
  }
}
