import 'package:autorent_desktop/models/city.dart';
import 'package:autorent_desktop/models/country.dart';
import 'package:autorent_desktop/models/fuel_type.dart';
import 'package:autorent_desktop/models/pickup_location.dart';
import 'package:autorent_desktop/models/transmission_type.dart';
import 'package:autorent_desktop/models/vehicle_category.dart';
import 'package:autorent_desktop/providers/city_provider.dart';
import 'package:autorent_desktop/providers/country_provider.dart';
import 'package:autorent_desktop/providers/fuel_type_provider.dart';
import 'package:autorent_desktop/providers/pickup_location_provider.dart';
import 'package:autorent_desktop/providers/transmission_type_provider.dart';
import 'package:autorent_desktop/providers/vehicle_category_provider.dart';
import 'package:autorent_desktop/screens/codebooks/codebook_form_screen.dart';
import 'package:autorent_desktop/screens/codebooks/codebook_list_screen.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class CountryListScreen extends StatelessWidget {
  const CountryListScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return CodebookListScreen<Country>(
      title: 'Countries',
      subtitle: 'Manage countries used by cities',
      icon: Icons.public,
      providerOf: (context) => context.read<CountryProvider>(),
      idOf: (item) => item.id,
      nameOf: (item) => item.name ?? 'this country',
      isActiveOf: (item) => item.isActive,
      columns: [
        CodebookColumn(label: 'Name', value: (item) => item.name ?? ''),
        CodebookColumn(label: 'Code', value: (item) => item.code ?? ''),
      ],
      formBuilder: (item) => CodebookFormScreen(
        listTitle: 'Countries',
        createTitle: 'Add Country',
        editTitle: 'Edit Country',
        isEditing: item != null,
        initialValue: {
          'name': item?.name ?? '',
          'code': item?.code ?? '',
          'isActive': item?.isActive ?? true,
        },
        fields: const [
          CodebookFormFieldConfig(
            name: 'name',
            label: 'Name',
            icon: Icons.public,
          ),
          CodebookFormFieldConfig(
            name: 'code',
            label: 'Code',
            icon: Icons.tag,
          ),
        ],
        onSave: (data) async {
          final provider = context.read<CountryProvider>();
          if (item?.id != null) {
            await provider.update(item!.id!, data);
          } else {
            await provider.insert(data);
          }
        },
      ),
    );
  }
}

class CityListScreen extends StatelessWidget {
  const CityListScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return CodebookListScreen<City>(
      title: 'Cities',
      subtitle: 'Manage cities and their countries',
      icon: Icons.location_city,
      providerOf: (context) => context.read<CityProvider>(),
      idOf: (item) => item.id,
      nameOf: (item) => item.name ?? 'this city',
      isActiveOf: (item) => item.isActive,
      columns: [
        CodebookColumn(label: 'Name', value: (item) => item.name ?? ''),
        CodebookColumn(
          label: 'Country',
          value: (item) => item.countryName ?? '',
        ),
      ],
      formBuilder: (item) => CodebookFormScreen(
        listTitle: 'Cities',
        createTitle: 'Add City',
        editTitle: 'Edit City',
        isEditing: item != null,
        initialValue: {
          'name': item?.name ?? '',
          'countryId': item?.countryId,
          'isActive': item?.isActive ?? true,
        },
        fields: const [
          CodebookFormFieldConfig(
            name: 'name',
            label: 'Name',
            icon: Icons.location_city,
          ),
        ],
        dropdownName: 'countryId',
        dropdownLabel: 'Country',
        loadDropdown: () async {
          final result = await context.read<CountryProvider>().get(filter: {
            'page': 1,
            'pageSize': 100,
          });
          return (result.items ?? [])
              .where((country) => country.id != null)
              .map(
                (country) => CodebookDropdownOption(
                  id: country.id!,
                  label: country.name ?? '',
                ),
              )
              .toList();
        },
        onSave: (data) async {
          final provider = context.read<CityProvider>();
          if (item?.id != null) {
            await provider.update(item!.id!, data);
          } else {
            await provider.insert(data);
          }
        },
      ),
    );
  }
}

class VehicleCategoryListScreen extends StatelessWidget {
  const VehicleCategoryListScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return CodebookListScreen<VehicleCategory>(
      title: 'Categories',
      subtitle: 'Manage vehicle categories',
      icon: Icons.category_outlined,
      providerOf: (context) => context.read<VehicleCategoryProvider>(),
      idOf: (item) => item.id,
      nameOf: (item) => item.name ?? 'this category',
      isActiveOf: (item) => item.isActive,
      columns: [
        CodebookColumn(label: 'Name', value: (item) => item.name ?? ''),
        CodebookColumn(
          label: 'Description',
          value: (item) => item.description ?? '',
        ),
      ],
      formBuilder: (item) => CodebookFormScreen(
        listTitle: 'Categories',
        createTitle: 'Add Category',
        editTitle: 'Edit Category',
        isEditing: item != null,
        initialValue: {
          'name': item?.name ?? '',
          'description': item?.description ?? '',
          'isActive': item?.isActive ?? true,
        },
        fields: const [
          CodebookFormFieldConfig(
            name: 'name',
            label: 'Name',
            icon: Icons.category_outlined,
          ),
          CodebookFormFieldConfig(
            name: 'description',
            label: 'Description',
            icon: Icons.notes,
            required: false,
            maxLines: 3,
          ),
        ],
        onSave: (data) async {
          final provider = context.read<VehicleCategoryProvider>();
          if (item?.id != null) {
            await provider.update(item!.id!, data);
          } else {
            await provider.insert(data);
          }
        },
      ),
    );
  }
}

class FuelTypeListScreen extends StatelessWidget {
  const FuelTypeListScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return CodebookListScreen<FuelType>(
      title: 'Fuel Types',
      subtitle: 'Manage fuel types',
      icon: Icons.local_gas_station_outlined,
      providerOf: (context) => context.read<FuelTypeProvider>(),
      idOf: (item) => item.id,
      nameOf: (item) => item.name ?? 'this fuel type',
      isActiveOf: (item) => item.isActive,
      columns: [
        CodebookColumn(label: 'Name', value: (item) => item.name ?? ''),
      ],
      formBuilder: (item) => _simpleNameForm(
        context: context,
        title: 'Fuel Type',
        itemId: item?.id,
        name: item?.name,
        isActive: item?.isActive,
        onSave: (data) async {
          final provider = context.read<FuelTypeProvider>();
          if (item?.id != null) {
            await provider.update(item!.id!, data);
          } else {
            await provider.insert(data);
          }
        },
      ),
    );
  }
}

class TransmissionTypeListScreen extends StatelessWidget {
  const TransmissionTypeListScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return CodebookListScreen<TransmissionType>(
      title: 'Transmission Types',
      subtitle: 'Manage transmission types',
      icon: Icons.settings_outlined,
      providerOf: (context) => context.read<TransmissionTypeProvider>(),
      idOf: (item) => item.id,
      nameOf: (item) => item.name ?? 'this transmission type',
      isActiveOf: (item) => item.isActive,
      columns: [
        CodebookColumn(label: 'Name', value: (item) => item.name ?? ''),
      ],
      formBuilder: (item) => _simpleNameForm(
        context: context,
        title: 'Transmission Type',
        itemId: item?.id,
        name: item?.name,
        isActive: item?.isActive,
        onSave: (data) async {
          final provider = context.read<TransmissionTypeProvider>();
          if (item?.id != null) {
            await provider.update(item!.id!, data);
          } else {
            await provider.insert(data);
          }
        },
      ),
    );
  }
}

class PickupLocationListScreen extends StatelessWidget {
  const PickupLocationListScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return CodebookListScreen<PickupLocation>(
      title: 'Pickup Locations',
      subtitle: 'Manage pickup locations and their cities',
      icon: Icons.place_outlined,
      providerOf: (context) => context.read<PickupLocationProvider>(),
      idOf: (item) => item.id,
      nameOf: (item) => item.name ?? 'this pickup location',
      isActiveOf: (item) => item.isActive,
      columns: [
        CodebookColumn(label: 'Name', value: (item) => item.name ?? ''),
        CodebookColumn(label: 'Address', value: (item) => item.address ?? ''),
        CodebookColumn(label: 'City', value: (item) => item.cityName ?? ''),
      ],
      formBuilder: (item) => CodebookFormScreen(
        listTitle: 'Pickup Locations',
        createTitle: 'Add Pickup Location',
        editTitle: 'Edit Pickup Location',
        isEditing: item != null,
        initialValue: {
          'name': item?.name ?? '',
          'address': item?.address ?? '',
          'cityId': item?.cityId,
          'isActive': item?.isActive ?? true,
        },
        fields: const [
          CodebookFormFieldConfig(
            name: 'name',
            label: 'Name',
            icon: Icons.place_outlined,
          ),
          CodebookFormFieldConfig(
            name: 'address',
            label: 'Address',
            icon: Icons.home_outlined,
          ),
        ],
        dropdownName: 'cityId',
        dropdownLabel: 'City',
        loadDropdown: () async {
          final result = await context.read<CityProvider>().get(filter: {
            'page': 1,
            'pageSize': 100,
          });
          return (result.items ?? [])
              .where((city) => city.id != null)
              .map(
                (city) => CodebookDropdownOption(
                  id: city.id!,
                  label: '${city.name ?? ''} (${city.countryName ?? ''})',
                ),
              )
              .toList();
        },
        onSave: (data) async {
          final provider = context.read<PickupLocationProvider>();
          if (item?.id != null) {
            await provider.update(item!.id!, data);
          } else {
            await provider.insert(data);
          }
        },
      ),
    );
  }
}

Widget _simpleNameForm({
  required BuildContext context,
  required String title,
  required int? itemId,
  required String? name,
  required bool? isActive,
  required Future<void> Function(Map<String, dynamic> data) onSave,
}) {
  return CodebookFormScreen(
    listTitle: title,
    createTitle: 'Add $title',
    editTitle: 'Edit $title',
    isEditing: itemId != null,
    initialValue: {
      'name': name ?? '',
      'isActive': isActive ?? true,
    },
    fields: [
      CodebookFormFieldConfig(
        name: 'name',
        label: 'Name',
        icon: Icons.label_outline,
      ),
    ],
    onSave: onSave,
  );
}
