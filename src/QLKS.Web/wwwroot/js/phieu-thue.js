(() => {
    const hopLoi = document.createElement("div");
    hopLoi.id = "loi-nhap-noi";
    hopLoi.className = "position-fixed bg-white border rounded-3 shadow px-3 py-2 small text-danger pe-none";
    hopLoi.style.zIndex = "1080";
    hopLoi.setAttribute("role", "status");
    hopLoi.hidden = true;

    const khung = document.createElement("div");
    khung.className = "d-flex align-items-start gap-2";
    const bieuTuong = document.createElement("span");
    bieuTuong.className = "badge rounded-pill bg-danger text-white flex-shrink-0";
    bieuTuong.setAttribute("aria-hidden", "true");
    bieuTuong.textContent = "!";
    const noiDungLoi = document.createElement("span");
    khung.append(bieuTuong, noiDungLoi);
    hopLoi.append(khung);
    document.body.append(hopLoi);

    let oDangBao = null;

    function anLoi(oNhap) {
        if (oNhap !== oDangBao) return;
        hopLoi.hidden = true;
        oDangBao.removeAttribute("aria-errormessage");
        oDangBao = null;
    }

    function datViTriLoi() {
        if (!oDangBao) return;
        const o = oDangBao.getBoundingClientRect();
        const le = 8;
        const rong = document.documentElement.clientWidth;
        const cao = window.innerHeight;
        if (!oDangBao.isConnected || o.bottom <= 0 || o.top >= cao || o.right <= 0 || o.left >= rong) {
            anLoi(oDangBao);
            return;
        }

        hopLoi.style.maxWidth = `${Math.min(300, rong - le * 2)}px`;
        const trai = Math.max(le, Math.min(o.left, rong - hopLoi.offsetWidth - le));
        const duoi = o.bottom + 6;
        const tren = duoi + hopLoi.offsetHeight <= cao - le
            ? duoi : Math.max(le, o.top - hopLoi.offsetHeight - 6);
        hopLoi.style.left = `${trai}px`;
        hopLoi.style.top = `${tren}px`;
    }

    function hienLoi(oNhap, thongBao) {
        if (oDangBao && oDangBao !== oNhap) anLoi(oDangBao);
        oDangBao = oNhap;
        if (!oNhap.validity.valid) {
            oNhap.setAttribute("aria-invalid", "true");
            oNhap.setAttribute("aria-errormessage", hopLoi.id);
        }
        hopLoi.hidden = false;
        noiDungLoi.textContent = thongBao;
        datViTriLoi();
    }

    window.addEventListener("resize", datViTriLoi);
    window.addEventListener("scroll", datViTriLoi, true);

    for (const bieuMau of document.querySelectorAll("[data-kiem-tra-nhap]")) {
        // Hủy thông báo của trình duyệt và chỉ báo ở trường đầu tiên cần sửa.
        bieuMau.addEventListener("invalid", event => {
            const oNhap = event.target;
            if (!oNhap.validity) return;
            event.preventDefault();
            const dauTien = Array.from(bieuMau.elements).find(o => o.willValidate && !o.validity.valid);
            if (dauTien !== oNhap) return;
            const thongBao = oNhap.validity.valueMissing
                ? oNhap.dataset.batBuoc || "Vui lòng điền thông tin bắt buộc."
                : oNhap.dataset.loiDinhDang || "Giá trị chưa đúng định dạng. Vui lòng kiểm tra lại.";
            oNhap.focus();
            hienLoi(oNhap, thongBao);
        }, true);
        const daThayDoi = event => {
            const oNhap = event.target;
            if (oNhap.validity?.valid) {
                oNhap.removeAttribute("aria-invalid");
                anLoi(oNhap);
            }
        };
        bieuMau.addEventListener("input", daThayDoi);
        bieuMau.addEventListener("change", daThayDoi);
        bieuMau.addEventListener("focusout", event => anLoi(event.target));
        bieuMau.addEventListener("keydown", event => {
            if (event.key !== "Escape" || oDangBao !== event.target) return;
            event.preventDefault();
            anLoi(event.target);
        });
    }

    function ganKiemTra(oNhap, thongBao, kyTuSai, kiemTraGiaTri) {
        oNhap.dataset.loiDinhDang = thongBao;

        function kiemTra(hienThongBao) {
            const sai = kyTuSai.test(oNhap.value) || kiemTraGiaTri?.(oNhap.value);
            oNhap.setCustomValidity(sai ? thongBao : "");
            if (hienThongBao && sai) hienLoi(oNhap, thongBao);
            else anLoi(oNhap);
        }

        function chanNhap(event, noiDung) {
            if (!noiDung || !kyTuSai.test(noiDung)) return;
            event.preventDefault();
            hienLoi(oNhap, thongBao);
        }

        oNhap.addEventListener("beforeinput", event => {
            if (!event.isComposing && event.cancelable) chanNhap(event, event.data);
        });
        oNhap.addEventListener("paste", event => {
            chanNhap(event, event.clipboardData?.getData("text"));
        });
        oNhap.addEventListener("input", () => kiemTra(true));
        kiemTra(false);
    }

    function ngayKhongTonTai(giaTri) {
        const phan = /^(\d{2})\/(\d{2})\/(\d{4})$/.exec(giaTri);
        if (!phan) return false;
        const ngay = Number(phan[1]);
        const thang = Number(phan[2]);
        const nam = Number(phan[3]);
        const moc = new Date(0);
        moc.setUTCFullYear(nam, thang - 1, ngay);
        return nam < 1 || moc.getUTCFullYear() !== nam || moc.getUTCMonth() !== thang - 1 || moc.getUTCDate() !== ngay;
    }

    const soPhieu = document.getElementById("SoPhieu");
    if (soPhieu) {
        ganKiemTra(soPhieu, "Nhập chữ số, có thể thêm PT ở đầu, ví dụ PT000001.", /[^0-9pPtT]/,
            giaTri => !/^(?:[Pp](?:[Tt][0-9]*)?|[0-9]*)$/.test(giaTri));
    }

    for (const oNgay of document.querySelectorAll("[data-ngay-van-ban]")) {
        ganKiemTra(oNgay, "Nhập ngày hợp lệ theo định dạng dd/MM/yyyy.", /[^0-9\/]/, ngayKhongTonTai);
    }

    function ngayISO(oNhap) {
        if (!oNhap?.value || !oNhap.validity.valid) return null;
        return oNhap.value.split("/").reverse().join("-");
    }

    const tuNgay = document.getElementById("TuNgay");
    const denNgay = document.getElementById("DenNgay");
    tuNgay?.form.addEventListener("submit", event => {
        const tu = ngayISO(tuNgay);
        const den = ngayISO(denNgay);
        if (tu && den && tu > den) {
            event.preventDefault();
            denNgay.focus();
            hienLoi(denNgay, "Đến ngày phải sau hoặc bằng từ ngày.");
        }
    });

    const form = document.querySelector("[data-form-khach]");
    if (!form) return;

    const danhSach = form.querySelector("[data-danh-sach-khach]");
    const them = form.querySelector("[data-them-khach]");
    const dem = form.querySelector("[data-so-khach]");
    const mau = document.getElementById("mau-khach");
    const gioiHan = Number(form.dataset.gioiHan) || Infinity;
    let coThayDoi = form.dataset.chuaLuu === "true";
    let dangLuu = false;
    const daGanLocCmnd = new WeakSet();

    function capNhatDanhSach() {
        Array.from(danhSach.rows).forEach((dong, i) => {
            dong.querySelector("[data-stt]").textContent = i + 1;
            for (const o of dong.querySelectorAll("[data-truong]")) {
                o.name = `Phieu.DanhSachKhach[${i}].${o.dataset.truong}`;
                o.id = `Phieu_DanhSachKhach_${i}__${o.dataset.truong}`;
            }
            const cmnd = dong.querySelector("[data-truong='CMND']");
            if (!daGanLocCmnd.has(cmnd)) {
                ganKiemTra(cmnd, "Số CMND hoặc hộ chiếu chỉ gồm chữ số và chữ cái không dấu.", /[^0-9A-Za-z]/);
                daGanLocCmnd.add(cmnd);
            }
            dong.querySelector("[data-bo-khach]").disabled = danhSach.rows.length <= 1;
        });
        dem.textContent = danhSach.rows.length;
        them.disabled = danhSach.rows.length >= gioiHan;
    }

    them.addEventListener("click", () => {
        if (danhSach.rows.length >= gioiHan) return;
        danhSach.append(mau.content.cloneNode(true));
        coThayDoi = true;
        capNhatDanhSach();
        danhSach.rows[danhSach.rows.length - 1].querySelector("[data-truong='TenKhach']").focus();
    });
    danhSach.addEventListener("click", event => {
        const nut = event.target.closest("[data-bo-khach]");
        if (!nut || danhSach.rows.length <= 1) return;
        nut.closest("tr").remove();
        coThayDoi = true;
        capNhatDanhSach();
        them.focus();
    });
    form.addEventListener("input", () => { coThayDoi = true; });
    function loiKhiLuu() {
        const ngay = form.querySelector("[data-ngay-van-ban]");
        const toiDa = document.querySelector("[data-ngay-toi-da]")?.dataset.ngayToiDa;
        if (toiDa && ngayISO(ngay) > toiDa)
            return [ngay, "Ngày bắt đầu không được sau ngày hôm nay."];

        const giayTo = new Map();
        for (const o of danhSach.querySelectorAll("input[data-truong]:required")) {
            if (!o.value.trim()) return [o, o.dataset.batBuoc];
            if (o.dataset.truong !== "CMND") continue;
            const so = o.value.toUpperCase();
            if (giayTo.has(so))
                return [o, `Số giấy tờ trùng với khách ở dòng ${giayTo.get(so)}.`];
            giayTo.set(so, o.closest("tr").sectionRowIndex + 1);
        }
        return null;
    }

    window.addEventListener("pageshow", () => {
        dangLuu = false;
        form.querySelector("[data-luu-phieu]").disabled = false;
    });
    form.addEventListener("submit", event => {
        const loi = loiKhiLuu();
        if (loi) {
            event.preventDefault();
            loi[0].focus();
            hienLoi(...loi);
            return;
        }
        if (dangLuu) {
            event.preventDefault();
            return;
        }
        dangLuu = true;
        form.querySelector("[data-luu-phieu]").disabled = true;
    });

    const dong = form.querySelector("[data-dong-phieu]");
    const xacNhanDong = document.getElementById("xac-nhan-dong-phieu");
    dong.addEventListener("click", event => {
        if (!coThayDoi) return;
        event.preventDefault();
        xacNhanDong.returnValue = "";
        xacNhanDong.showModal();
    });
    xacNhanDong.addEventListener("close", () => {
        if (xacNhanDong.returnValue === "dong") window.location.assign(dong.href);
    });
    form.addEventListener("keydown", event => {
        if (event.key === "Escape" && !event.defaultPrevented && event.target.tagName !== "SELECT") {
            event.preventDefault();
            dong.click();
        }
    });
    capNhatDanhSach();
})();
