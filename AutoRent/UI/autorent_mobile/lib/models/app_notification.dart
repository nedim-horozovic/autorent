class AppNotification {
  int? id;
  String? title;
  String? message;
  String? statusLabel;
  bool? isRead;
  String? createdAt;

  AppNotification({
    this.id,
    this.title,
    this.message,
    this.statusLabel,
    this.isRead,
    this.createdAt,
  });

  factory AppNotification.fromJson(Map<String, dynamic> json) {
    return AppNotification(
      id: json['id'] as int?,
      title: json['title'] as String?,
      message: json['message'] as String?,
      statusLabel: json['statusLabel'] as String?,
      isRead: json['isRead'] as bool?,
      createdAt: json['createdAt'] as String?,
    );
  }
}
