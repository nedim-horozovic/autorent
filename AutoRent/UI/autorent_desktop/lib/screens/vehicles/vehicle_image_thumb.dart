import 'dart:convert';

import 'package:autorent_desktop/providers/vehicle_provider.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class VehicleImageThumb extends StatefulWidget {
  final int? vehicleId;
  final int? imageId;
  final double width;
  final double height;

  const VehicleImageThumb({
    super.key,
    required this.vehicleId,
    required this.imageId,
    this.width = 72,
    this.height = 48,
  });

  @override
  State<VehicleImageThumb> createState() => _VehicleImageThumbState();
}

class _VehicleImageThumbState extends State<VehicleImageThumb> {
  String? _base64;
  bool _loading = false;

  @override
  void initState() {
    super.initState();
    _load();
  }

  @override
  void didUpdateWidget(covariant VehicleImageThumb oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (oldWidget.vehicleId != widget.vehicleId ||
        oldWidget.imageId != widget.imageId) {
      _load();
    }
  }

  Future<void> _load() async {
    if (widget.vehicleId == null || widget.imageId == null) {
      setState(() {
        _base64 = null;
        _loading = false;
      });
      return;
    }

    setState(() => _loading = true);
    try {
      final image = await context.read<VehicleProvider>().getImage(
            widget.vehicleId!,
            widget.imageId!,
          );
      if (!mounted) return;
      setState(() {
        _base64 = image.base64Content;
        _loading = false;
      });
    } catch (_) {
      if (!mounted) return;
      setState(() {
        _base64 = null;
        _loading = false;
      });
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    Widget child;
    if (_loading) {
      child = const Center(
        child: SizedBox(
          width: 16,
          height: 16,
          child: CircularProgressIndicator(strokeWidth: 2),
        ),
      );
    } else if (_base64 != null && _base64!.isNotEmpty) {
      child = Image.memory(
        base64Decode(_base64!),
        fit: BoxFit.cover,
        width: widget.width,
        height: widget.height,
      );
    } else {
      child = Icon(
        Icons.directions_car_outlined,
        color: theme.colorScheme.outline,
      );
    }

    return ClipRRect(
      borderRadius: BorderRadius.circular(6),
      child: Container(
        width: widget.width,
        height: widget.height,
        color: theme.colorScheme.surfaceContainerHighest,
        alignment: Alignment.center,
        child: child,
      ),
    );
  }
}
