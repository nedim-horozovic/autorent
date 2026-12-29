import 'package:autorent_mobile/models/reservation.dart';
import 'package:autorent_mobile/providers/damage_report_provider.dart';
import 'package:autorent_mobile/screens/damage_report_details_screen.dart';
import 'package:file_picker/file_picker.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class DamageReportFormScreen extends StatefulWidget {
  const DamageReportFormScreen({super.key, required this.reservation});

  final Reservation reservation;

  @override
  State<DamageReportFormScreen> createState() => _DamageReportFormScreenState();
}

class _PickedPhoto {
  _PickedPhoto({required this.fileName, required this.bytes});

  final String fileName;
  final List<int> bytes;
}

class _DamageReportFormScreenState extends State<DamageReportFormScreen> {
  final TextEditingController _descriptionController = TextEditingController();
  final List<_PickedPhoto> _photos = [];
  String _type = 'Physical damage';
  bool _saving = false;

  static const _types = [
    'Malfunction',
    'Physical damage',
    'Functional issue',
  ];

  @override
  void dispose() {
    _descriptionController.dispose();
    super.dispose();
  }

  Future<void> _pickPhoto() async {
    try {
      final result = await FilePicker.pickFiles(type: FileType.image);
      if (result == null || result.files.isEmpty) return;
      final file = result.files.first;
      final bytes = await file.xFile.readAsBytes();
      if (!mounted) return;
      setState(() {
        _photos.add(_PickedPhoto(fileName: file.name, bytes: bytes));
      });
    } catch (e) {
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(e.toString())),
      );
    }
  }

  Future<void> _submit() async {
    final description = _descriptionController.text.trim();
    if (description.isEmpty) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Description is required.')),
      );
      return;
    }
    if (widget.reservation.id == null) return;

    setState(() => _saving = true);
    try {
      final provider = context.read<DamageReportProvider>();
      final report = await provider.create(
        reservationId: widget.reservation.id!,
        type: _type,
        description: description,
      );
      if (report.id != null) {
        for (final photo in _photos) {
          await provider.uploadPhoto(
            reportId: report.id!,
            fileName: photo.fileName,
            bytes: photo.bytes,
          );
        }
      }
      if (!mounted) return;
      await Navigator.of(context).pushReplacement(
        MaterialPageRoute(
          builder: (context) => DamageReportDetailsScreen(reportId: report.id!),
        ),
      );
    } catch (e) {
      if (!mounted) return;
      setState(() => _saving = false);
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(e.toString())),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Report an issue')),
      body: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          Text(
            widget.reservation.vehicleName ?? '',
            style: Theme.of(context)
                .textTheme
                .headlineSmall
                ?.copyWith(fontWeight: FontWeight.bold),
          ),
          const SizedBox(height: 8),
          const Text('Choose the problem type, describe it and attach photos.'),
          const SizedBox(height: 16),
          DropdownButtonFormField<String>(
            initialValue: _type,
            decoration: const InputDecoration(
              labelText: 'Problem type',
              border: OutlineInputBorder(),
            ),
            items: _types
                .map(
                  (type) => DropdownMenuItem<String>(
                    value: type,
                    child: Text(type),
                  ),
                )
                .toList(),
            onChanged: _saving
                ? null
                : (value) {
                    if (value == null) return;
                    setState(() => _type = value);
                  },
          ),
          const SizedBox(height: 16),
          TextField(
            controller: _descriptionController,
            maxLines: 5,
            maxLength: 1000,
            enabled: !_saving,
            decoration: const InputDecoration(
              labelText: 'Description',
              border: OutlineInputBorder(),
            ),
          ),
          const SizedBox(height: 8),
          OutlinedButton.icon(
            onPressed: _saving ? null : _pickPhoto,
            icon: const Icon(Icons.add_a_photo_outlined),
            label: Text('Add photo (${_photos.length})'),
          ),
          if (_photos.isNotEmpty) ...[
            const SizedBox(height: 8),
            ..._photos.asMap().entries.map(
                  (entry) => ListTile(
                    contentPadding: EdgeInsets.zero,
                    leading: const Icon(Icons.image_outlined),
                    title: Text(entry.value.fileName),
                    trailing: IconButton(
                      icon: const Icon(Icons.close),
                      onPressed: _saving
                          ? null
                          : () => setState(() => _photos.removeAt(entry.key)),
                    ),
                  ),
                ),
          ],
          const SizedBox(height: 16),
          FilledButton(
            onPressed: _saving ? null : _submit,
            child: Text(_saving ? 'Submitting...' : 'Submit report'),
          ),
        ],
      ),
    );
  }
}
