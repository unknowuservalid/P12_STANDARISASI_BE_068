-- Jalankan di Query Tool pada database db_helpdesk
SET search_path TO app_helpdesk;

-- 1. KAT_MST_GetData
CREATE OR REPLACE FUNCTION kat_mst_getdata(
    p_keyword VARCHAR,
    p_status  VARCHAR,
    p_urut    VARCHAR,
    p_halaman INT,
    p_limit   INT)
RETURNS TABLE (rownum BIGINT, count BIGINT, kat_id INT, kat_nama VARCHAR, kat_deskripsi VARCHAR, kat_status VARCHAR)
LANGUAGE sql
AS $$
    WITH data AS (
        SELECT k.*, COUNT(*) OVER () AS total
        FROM app_helpdesk.mst_kategori k
        WHERE (p_keyword = '' OR k.kat_nama ILIKE '%' || p_keyword || '%')
          AND (p_status = '' OR k.kat_status = p_status)
    ), urut AS (
        SELECT d.*, ROW_NUMBER() OVER (ORDER BY
            CASE WHEN p_urut = 'kat_nama asc'  THEN d.kat_nama END ASC,
            CASE WHEN p_urut = 'kat_nama desc' THEN d.kat_nama END DESC,
            CASE WHEN p_urut = 'kat_id desc'   THEN d.kat_id   END DESC,
            d.kat_id ASC) AS nomor
        FROM data d
    )
    SELECT u.nomor, u.total, u.kat_id, u.kat_nama, u.kat_deskripsi, u.kat_status
    FROM urut u
    ORDER BY u.nomor
    LIMIT p_limit OFFSET (p_halaman - 1) * p_limit;
$$;

-- 2. KAT_MST_Detail
CREATE OR REPLACE FUNCTION kat_mst_detail(p_id INT)
RETURNS SETOF app_helpdesk.mst_kategori
LANGUAGE sql
AS $$
    SELECT * FROM app_helpdesk.mst_kategori WHERE kat_id = p_id;
$$;

-- 3. KAT_MST_Create (Tugas c: return -1 jika nama kategori sudah digunakan)
CREATE OR REPLACE FUNCTION kat_mst_create(
    p_namakategori VARCHAR,
    p_deskripsi    VARCHAR,
    p_createdby    VARCHAR)
RETURNS INT
LANGUAGE plpgsql
AS $$
DECLARE
    v_id INT;
BEGIN
    IF EXISTS (
        SELECT 1
        FROM app_helpdesk.mst_kategori
        WHERE LOWER(TRIM(kat_nama)) = LOWER(TRIM(p_namakategori))
    ) THEN
        RETURN -1;
    END IF;

    INSERT INTO app_helpdesk.mst_kategori (kat_nama, kat_deskripsi, kat_created_by)
    VALUES (TRIM(p_namakategori), COALESCE(p_deskripsi, ''), p_createdby)
    RETURNING kat_id INTO v_id;

    RETURN v_id;
END;
$$;

-- 4. KAT_MST_Edit (Tugas c: return -1 jika nama dipakai kategori lain, 0 jika id tidak ada)
CREATE OR REPLACE FUNCTION kat_mst_edit(
    p_id           INT,
    p_namakategori VARCHAR,
    p_deskripsi    VARCHAR,
    p_updatedby    VARCHAR)
RETURNS INT
LANGUAGE plpgsql
AS $$
DECLARE
    v_count INT;
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM app_helpdesk.mst_kategori WHERE kat_id = p_id
    ) THEN
        RETURN 0;
    END IF;

    IF EXISTS (
        SELECT 1
        FROM app_helpdesk.mst_kategori
        WHERE LOWER(TRIM(kat_nama)) = LOWER(TRIM(p_namakategori))
          AND kat_id <> p_id
    ) THEN
        RETURN -1;
    END IF;

    UPDATE app_helpdesk.mst_kategori
    SET kat_nama       = TRIM(p_namakategori),
        kat_deskripsi  = COALESCE(p_deskripsi, ''),
        kat_modif_by   = p_updatedby,
        kat_modif_date = NOW()
    WHERE kat_id = p_id;

    GET DIAGNOSTICS v_count = ROW_COUNT;
    RETURN v_count;
END;
$$;

-- 5. KAT_MST_SetStatus
CREATE OR REPLACE FUNCTION kat_mst_setstatus(
    p_id        INT,
    p_updatedby VARCHAR)
RETURNS INT
LANGUAGE sql
AS $$
    WITH ubah AS (
        UPDATE app_helpdesk.mst_kategori
        SET kat_status     = CASE WHEN kat_status = 'Aktif' THEN 'Tidak Aktif' ELSE 'Aktif' END,
            kat_modif_by   = p_updatedby,
            kat_modif_date = NOW()
        WHERE kat_id = p_id
        RETURNING 1
    )
    SELECT COUNT(*)::INT FROM ubah;
$$;

-- 6. KAT_MST_GetListAktif (Tugas d: daftar pilihan id & nama kategori Aktif tanpa paging)
CREATE OR REPLACE FUNCTION kat_mst_getlistaktif()
RETURNS TABLE (kat_id INT, kat_nama VARCHAR)
LANGUAGE sql
AS $$
    SELECT kat_id, kat_nama
    FROM app_helpdesk.mst_kategori
    WHERE kat_status = 'Aktif'
    ORDER BY kat_nama ASC;
$$;