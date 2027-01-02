# Cụm điều khiển xả khí, xả bọt trên mặt bằng (thao tác `khi_bot`)

Mã: `07_CAD/09_PCCC/08_KHI_BOT/cad/`. Ca thử: `07_CAD/04_KIEM_THU/ca_khi_bot.ps1`. Chỗ nào ghi **đề xuất** là học ở bản vẽ mẫu, chưa có điều khoản; số trong ngoặc là số hồ sơ thấy vẽ như vậy.

## Trước khi gọi
1. Phòng hoặc vùng xả đã có `PCCC_VUNG`; chỗ ngoài cửa (hành lang, hiên) cũng có vùng thì tủ, nút mới đặt được phía ngoài.
2. Số bình, lượng khí, số lít bọt, cỡ van: lấy từ bảng tính. Thao tác không tính. Chưa có bản nguyên văn TCVN 7161, TCVN 13333 trong kho nên không suy ra được.
3. Kho, xưởng chia nhiều vùng xả: mỗi vùng một `PCCC_VUNG`, mỗi vùng gọi một lần, `ten` ghi số vùng.

## Máy vẽ gì
| Thứ | Chỗ đặt | Căn cứ |
|---|---|---|
| Cặp đầu nhiệt + đầu khói, hai mạch riêng | lưới theo đầu nhiệt (`03_DU_LIEU/khoang_cach_rai.json`), đầu khói cách đầu nhiệt 0,45 m | mỗi điểm phải được hai đầu thuộc hai kênh kiểm soát: TCVN 7568-14:2025 5.13.2; 0,45 m là đề xuất (2 hồ sơ: 0,45 và 0,78) |
| Nút tạm dừng, nút xả, tủ, module về báo cháy | một dãy cạnh cửa, phía ngoài | đề xuất (3 hồ sơ) |
| Đèn cảnh báo, còi đèn | ngay trên cửa, phía ngoài | đề xuất (2 hồ sơ) |
| Chuông | trong phòng, cạnh cửa | đề xuất (tổng hợp các hồ sơ khí, bọt đã học) |
| Bình khí | một dãy sát tường xa cửa; sol-khí chia đều theo tường | đề xuất (2 hồ sơ sol-khí treo bình dọc tường) |
| Van giám sát, van xả tràn, van giám sát | vuông góc với tường ngoài, ống xuyên tường ra phía ống chính | đề xuất (1 hồ sơ nhiều vùng xả); hồ sơ khác dùng van điện từ: `kieu_van` "dien_tu" |
| Câu dẫn | trong phòng đó, trên tờ nước và tờ báo cháy chung | đề xuất (khí 4 trên 4 hồ sơ, bọt 3 trên 5): không để phòng trống trên tờ khác |

## Soát sau khi vẽ
- Đọc `canh_bao`: chỗ nào máy không đặt được thì có một câu kèm toạ độ.
- "Mảng tường có nét lạ": trong bề dày tường có nét thứ ba (ranh chống cháy, lớp trát, cửa sổ). Là cửa sổ thì dời đi.
- Thời gian trễ xả phải đủ cho người thoát ra: QCVN 10:2025/BCA 2.5.3. Bình tự kích hoạt: 2.5.5 cùng quy chuẩn.
- Trước khi xả phải dừng quạt, đóng van gió của phòng: nối vào tờ thông gió.
- Dây máy vẽ: hai mạch đầu báo, dây tới bình hoặc van xả. Dây tới nút, chuông, đèn, và dây module về tủ báo cháy chưa vẽ nên bóc khối lượng thiếu đoạn này.
