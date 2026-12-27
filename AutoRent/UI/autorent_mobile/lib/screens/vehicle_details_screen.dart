import 'dart:convert';

import 'package:autorent_mobile/models/vehicle.dart';
import 'package:autorent_mobile/models/vehicle_image.dart';
import 'package:autorent_mobile/providers/favorite_provider.dart';
import 'package:autorent_mobile/providers/recommendation_signal_provider.dart';
import 'package:autorent_mobile/providers/vehicle_provider.dart';
import 'package:autorent_mobile/screens/reservation_form_screen.dart';
import 'package:autorent_mobile/screens/vehicle_image_thumb.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class VehicleDetailsScreen extends StatefulWidget {
  final int vehicleId;

  const VehicleDetailsScreen({super.key, required this.vehicleId});

  @override
  State<VehicleDetailsScreen> createState() => _VehicleDetailsScreenState();
}

class _VehicleDetailsScreenState extends State<VehicleDetailsScreen> {
  Vehicle? _vehicle;
  final Map<int, String> _imageContents = {};
  bool _loading = true;
  bool _favoriteBusy = false;
  bool _isFavorite = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      final provider = context.read<VehicleProvider>();
      final favoriteProvider = context.read<FavoriteProvider>();
      final signalProvider = context.read<RecommendationSignalProvider>();
      final vehicle = await provider.getById(widget.vehicleId);
      final isFavorite = await favoriteProvider.isFavorite(widget.vehicleId);
      if (vehicle.categoryId != null) {
        try {
          await signalProvider.recordCategoryView(vehicle.categoryId!);
        } catch (_) {
        }
      }
      final contents = <int, String>{};
      for (final image in vehicle.images ?? <VehicleImage>[]) {
        if (image.id == null) continue;
        final content = await provider.getImage(widget.vehicleId, image.id!);
        if (content.base64Content != null) {
          contents[image.id!] = content.base64Content!;
        }
      }
      if (!mounted) return;
      setState(() {
        _vehicle = vehicle;
        _imageContents
          ..clear()
          ..addAll(contents);
        _isFavorite = isFavorite;
        _loading = false;
      });
    } catch (e) {
      if (!mounted) return;
      setState(() {
        _loading = false;
        _error = e.toString();
      });
    }
  }

  Future<void> _toggleFavorite() async {
    if (_favoriteBusy) return;
    setState(() => _favoriteBusy = true);
    try {
      final provider = context.read<FavoriteProvider>();
      if (_isFavorite) {
        await provider.removeFavorite(widget.vehicleId);
      } else {
        await provider.add(widget.vehicleId);
      }
      if (!mounted) return;
      setState(() {
        _isFavorite = !_isFavorite;
        _favoriteBusy = false;
      });
    } catch (e) {
      if (!mounted) return;
      setState(() => _favoriteBusy = false);
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(e.toString())),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    final vehicle = _vehicle;
    final available = vehicle?.status == 'Available';

    return Scaffold(
      appBar: AppBar(
        title: Text(vehicle?.name ?? 'Vehicle details'),
        actions: [
          if (!_loading && vehicle != null)
            IconButton(
              tooltip: _isFavorite ? 'Remove from favorites' : 'Add to favorites',
              onPressed: _favoriteBusy ? null : _toggleFavorite,
              icon: Icon(
                _isFavorite ? Icons.favorite : Icons.favorite_border,
              ),
            ),
        ],
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(child: Text(_error!))
              : vehicle == null
                  ? const Center(child: Text('Vehicle was not found.'))
                  : ListView(
                      padding: const EdgeInsets.all(16),
                      children: [
                        if ((vehicle.images ?? []).isEmpty)
                          VehicleImageThumb(
                            vehicleId: vehicle.id,
                            imageId: vehicle.primaryImageId,
                            height: 200,
                          )
                        else
                          SizedBox(
                            height: 200,
                            child: PageView(
                              children: (vehicle.images ?? []).map((image) {
                                final content = image.id == null
                                    ? null
                                    : _imageContents[image.id!];
                                if (content == null) {
                                  return const Center(
                                    child: Icon(Icons.image_not_supported_outlined),
                                  );
                                }
                                return Image.memory(
                                  base64Decode(content),
                                  fit: BoxFit.cover,
                                );
                              }).toList(),
                            ),
                          ),
                        const SizedBox(height: 16),
                        Text(
                          vehicle.name ?? '',
                          style: Theme.of(context)
                              .textTheme
                              .headlineSmall
                              ?.copyWith(fontWeight: FontWeight.bold),
                        ),
                        const SizedBox(height: 8),
                        Text(
                          '${vehicle.dailyPrice?.toStringAsFixed(2) ?? '0.00'} ${vehicle.currency ?? 'EUR'} / day',
                          style: Theme.of(context).textTheme.titleMedium,
                        ),
                        const SizedBox(height: 16),
                        _row('Category', vehicle.categoryName),
                        _row('Fuel', vehicle.fuelTypeName),
                        _row('Transmission', vehicle.transmissionTypeName),
                        _row('Registration', vehicle.registrationNumber),
                        _row(
                          'Seats',
                          vehicle.seats?.toString() ?? '-',
                        ),
                        _row(
                          'Capacity',
                          vehicle.capacityKg == null
                              ? '-'
                              : '${vehicle.capacityKg} kg',
                        ),
                        _row(
                          'Status',
                          vehicle.status == 'InService'
                              ? 'In service'
                              : vehicle.status,
                        ),
                        _row(
                          'Pickup location',
                          '${vehicle.pickupLocationName ?? ''} (${vehicle.cityName ?? ''})',
                        ),
                        _row('Description', vehicle.description),
                        const SizedBox(height: 20),
                        FilledButton(
                          onPressed: available
                              ? () {
                                  Navigator.of(context).push(
                                    MaterialPageRoute(
                                      builder: (context) =>
                                          ReservationFormScreen(vehicle: vehicle),
                                    ),
                                  );
                                }
                              : null,
                          child: const Text('Reserve now'),
                        ),
                        if (!available) ...[
                          const SizedBox(height: 8),
                          Text(
                            vehicle.status == 'Rented'
                                ? 'This vehicle is currently rented and cannot be reserved.'
                                : 'This vehicle is in service and cannot be reserved.',
                            style: TextStyle(
                              color: Theme.of(context).colorScheme.error,
                            ),
                          ),
                        ],
                      ],
                    ),
    );
  }

  Widget _row(String label, String? value) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 8),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          SizedBox(
            width: 130,
            child: Text(
              label,
              style: const TextStyle(fontWeight: FontWeight.w600),
            ),
          ),
          Expanded(child: Text(value == null || value.isEmpty ? '-' : value)),
        ],
      ),
    );
  }
}
