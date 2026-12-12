(() => {
    // UTC dùng để tính lịch theo ngày, giờ địa phương chỉ dùng để xác định hôm nay.
    function ngayUtc(nam, thang, ngay) {
        const moc = new Date(0);
        moc.setUTCFullYear(nam, thang - 1, ngay);
        return moc;
    }

    function docNgay(giaTri) {
        const phan = /^(\d{2})\/(\d{2})\/(\d{4})$/.exec(giaTri);
        if (!phan) return null;
        const [ngay, thang, nam] = phan.slice(1).map(Number);
        const moc = ngayUtc(nam, thang, ngay);
        return nam > 0 && moc.getUTCFullYear() === nam && moc.getUTCMonth() + 1 === thang
            && moc.getUTCDate() === ngay ? moc : null;
    }

    function dinhDangNgay(ngay) {
        return `${String(ngay.getUTCDate()).padStart(2, "0")}/${String(ngay.getUTCMonth() + 1).padStart(2, "0")}/${String(ngay.getUTCFullYear()).padStart(4, "0")}`;
    }

    for (const nhom of document.querySelectorAll("[data-nhap-ngay]")) {
        const oNgay = nhom.querySelector("[data-ngay-van-ban]");
        const mo = nhom.querySelector("[data-mo-lich]");
        const lich = document.getElementById(mo.getAttribute("aria-controls"));
        if (typeof lich?.showModal !== "function") continue;
        const tieuDe = lich.querySelector("[data-ten-thang]");
        const truoc = lich.querySelector("[data-thang-truoc]");
        const sau = lich.querySelector("[data-thang-sau]");
        const luoi = lich.querySelector("[data-cac-ngay]");
        const nutHomNay = lich.querySelector("[data-hom-nay]");
        const dong = lich.querySelector("[data-dong-lich]");
        const gioDiaPhuong = new Date();
        const homNay = ngayUtc(gioDiaPhuong.getFullYear(), gioDiaPhuong.getMonth() + 1, gioDiaPhuong.getDate());
        const ngayToiDa = lich.dataset.ngayToiDa ? new Date(lich.dataset.ngayToiDa + "T00:00:00Z") : null;
        let thangXem = homNay;

        function chonNgay(ngay) {
            oNgay.value = dinhDangNgay(ngay);
            oNgay.dispatchEvent(new Event("input", { bubbles: true }));
            lich.close();
            oNgay.focus();
        }

        function veThang() {
            const nam = thangXem.getUTCFullYear();
            const thang = thangXem.getUTCMonth() + 1;
            const ngayDau = ngayUtc(nam, thang, 1);
            const soOTrong = (ngayDau.getUTCDay() + 6) % 7;
            const soNgay = ngayUtc(nam, thang + 1, 0).getUTCDate();
            const daChon = docNgay(oNgay.value);
            tieuDe.textContent = `Tháng ${thang} năm ${nam}`;
            truoc.disabled = nam === 1 && thang === 1;
            sau.disabled = (nam === 9999 && thang === 12) || Boolean(ngayToiDa && ngayUtc(nam, thang + 1, 1) > ngayToiDa);
            nutHomNay.disabled = Boolean(ngayToiDa && homNay > ngayToiDa);
            luoi.replaceChildren();

            for (let i = 0; i < Math.ceil((soNgay + soOTrong) / 7) * 7; i++) {
                if (i % 7 === 0) luoi.insertRow();
                const o = luoi.rows[luoi.rows.length - 1].insertCell();
                const so = i - soOTrong + 1;
                if (so < 1 || so > soNgay) continue;
                const ngay = ngayUtc(nam, thang, so);
                const nut = document.createElement("button");
                nut.type = "button";
                const dangChon = daChon?.getTime() === ngay.getTime();
                nut.className = `btn btn-sm w-100 ${dangChon ? "btn-dark" : "btn-outline-secondary"}`;
                nut.textContent = so;
                nut.setAttribute("aria-label", `Chọn ngày ${dinhDangNgay(ngay)}`);
                nut.setAttribute("aria-pressed", String(dangChon));
                if (ngay.getTime() === homNay.getTime()) nut.setAttribute("aria-current", "date");
                nut.disabled = Boolean(ngayToiDa && ngay > ngayToiDa);
                nut.addEventListener("click", () => chonNgay(ngay));
                o.append(nut);
            }
        }

        function doiThang(buoc) {
            thangXem = ngayUtc(thangXem.getUTCFullYear(), thangXem.getUTCMonth() + 1 + buoc, 1);
            veThang();
            if (document.activeElement.disabled) (buoc > 0 ? truoc : sau).focus();
        }

        mo.classList.remove("d-none");
        mo.addEventListener("click", () => {
            const daChon = docNgay(oNgay.value) ?? homNay;
            thangXem = ngayToiDa && daChon > ngayToiDa ? ngayToiDa : daChon;
            veThang();
            lich.showModal();
            const ngayFocus = luoi.querySelector('button[aria-pressed="true"]:enabled')
                ?? luoi.querySelector('button[aria-current="date"]:enabled')
                ?? luoi.querySelector("button:enabled");
            ngayFocus?.focus();
        });
        truoc.addEventListener("click", () => doiThang(-1));
        sau.addEventListener("click", () => doiThang(1));
        nutHomNay.addEventListener("click", () => chonNgay(homNay));
        dong.addEventListener("click", () => lich.close());
    }
})();
