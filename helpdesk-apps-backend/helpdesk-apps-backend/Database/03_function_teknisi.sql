SET search_path TO app_helpdesk;

-- 1. TEK_MST_GetData
CREATE OR REPLACE FUNCTION tek_mst_getdata(
    p_keyword VARCHAR,
    p_status  VARCHAR,
    p_urut    VARCHAR,
    p_halaman INT,
    p_limit   INT)
RETURNS TABLE (rownum BIGINT, count BIGINT, tek_id INT, tek_nama VARCHAR, tek_email VARCHAR, tek_no_hp VARCHAR, tek_status VARCHAR)
LANGUAGE sql
AS $$
    WITH data AS (
        SELECT t.*, COUNT(*) OVER () AS total
        FROM app_helpdesk.mst_teknisi t
        WHERE (p_keyword = '' OR t.tek_nama ILIKE '%' || p_keyword || '%' OR t.tek_email ILIKE '%' || p_keyword || '%')
          AND (p_status = '' OR t.tek_status = p_status)
    ), urut AS (
        SELECT d.*, ROW_NUMBER() OVER (ORDER BY
            CASE WHEN p_urut = 'tek_nama asc'  THEN d.tek_nama END ASC,
            CASE WHEN p_urut = 'tek_nama desc' THEN d.tek_nama END DESC,
            CASE WHEN p_urut = 'tek_id desc'   THEN d.tek_id   END DESC,
            d.tek_id ASC) AS nomor
        FROM data d
    )
    SELECT u.nomor, u.total, u.tek_id, u.tek_nama, u.tek_email, u.tek_no_hp, u.tek_status
    FROM urut u
    ORDER BY u.nomor
    LIMIT p_limit OFFSET (p_halaman - 1) * p_limit;
$$;

-- 2. TEK_MST_Detail
CREATE OR REPLACE FUNCTION tek_mst_detail(p_id INT)
RETURNS SETOF app_helpdesk.mst_teknisi
LANGUAGE sql
AS $$
    SELECT * FROM app_helpdesk.mst_teknisi WHERE tek_id = p_id;
$$;

-- 3. TEK_MST_Create
CREATE OR REPLACE FUNCTION tek_mst_create(
    p_namateknisi VARCHAR,
    p_email       VARCHAR,
    p_nohp        VARCHAR,
    p_createdby   VARCHAR)
RETURNS INT
LANGUAGE sql
AS $$
    INSERT INTO app_helpdesk.mst_teknisi (tek_nama, tek_email, tek_no_hp, tek_created_by)
    VALUES (TRIM(p_namateknisi), TRIM(p_email), TRIM(p_nohp), p_createdby)
    RETURNING tek_id;
$$;

-- 4. TEK_MST_Edit
CREATE OR REPLACE FUNCTION tek_mst_edit(
    p_id          INT,
    p_namateknisi VARCHAR,
    p_email       VARCHAR,
    p_nohp        VARCHAR,
    p_updatedby   VARCHAR)
RETURNS INT
LANGUAGE sql
AS $$
    WITH ubah AS (
        UPDATE app_helpdesk.mst_teknisi
        SET tek_nama       = TRIM(p_namateknisi),
            tek_email      = TRIM(p_email),
            tek_no_hp      = TRIM(p_nohp),
            tek_modif_by   = p_updatedby,
            tek_modif_date = NOW()
        WHERE tek_id = p_id
        RETURNING 1
    )
    SELECT COUNT(*)::INT FROM ubah;
$$;

-- 5. TEK_MST_SetStatus
CREATE OR REPLACE FUNCTION tek_mst_setstatus(
    p_id        INT,
    p_updatedby VARCHAR)
RETURNS INT
LANGUAGE sql
AS $$
    WITH ubah AS (
        UPDATE app_helpdesk.mst_teknisi
        SET tek_status     = CASE WHEN tek_status = 'Aktif' THEN 'Tidak Aktif' ELSE 'Aktif' END,
            tek_modif_by   = p_updatedby,
            tek_modif_date = NOW()
        WHERE tek_id = p_id
        RETURNING 1
    )
    SELECT COUNT(*)::INT FROM ubah;
$$;