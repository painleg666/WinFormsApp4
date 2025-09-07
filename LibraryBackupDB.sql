--
-- PostgreSQL database dump
--

-- Dumped from database version 17.2
-- Dumped by pg_dump version 17.2

-- Started on 2025-09-07 15:39:20

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 217 (class 1259 OID 25052)
-- Name: Library_full; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Library_full" (
    id integer NOT NULL,
    name character varying(100),
    author character varying(100),
    year integer
);


ALTER TABLE public."Library_full" OWNER TO postgres;

--
-- TOC entry 218 (class 1259 OID 25055)
-- Name: Library_full_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Library_full_id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Library_full_id_seq" OWNER TO postgres;

--
-- TOC entry 4796 (class 0 OID 0)
-- Dependencies: 218
-- Name: Library_full_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Library_full_id_seq" OWNED BY public."Library_full".id;


--
-- TOC entry 4641 (class 2604 OID 25056)
-- Name: Library_full id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Library_full" ALTER COLUMN id SET DEFAULT nextval('public."Library_full_id_seq"'::regclass);


--
-- TOC entry 4789 (class 0 OID 25052)
-- Dependencies: 217
-- Data for Name: Library_full; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Library_full" (id, name, author, year) FROM stdin;
1	Преступление и наказание	Фёдор Достоевский	1866
2	Идиот	Фёдор Достоевский	1869
3	Братья Карамазовы	Фёдор Достоевский	1880
4	Война и мир	Лев Толстой	1869
5	Анна Каренина	Лев Толстой	1878
6	Воскресение	Лев Толстой	1899
7	Евгений Онегин	Александр Пушкин	1833
8	Капитанская дочка	Александр Пушкин	1836
9	Пиковая дама	Александр Пушкин	1834
10	Герой нашего времени	Михаил Лермонтов	1840
11	Демон	Михаил Лермонтов	1842
12	Доктор Живаго	Борис Пастернак	1957
13	Собачье сердце	Михаил Булгаков	1925
14	Белая гвардия	Михаил Булгаков	1925
15	Мастер и Маргарита	Михаил Булгаков	1967
16	Дети Арбата	Анатолий Рыбаков	1987
17	Тихий Дон	Михаил Шолохов	1940
18	Поднятая целина	Михаил Шолохов	1932
19	Живи и помни	Валентин Распутин	1974
20	Прощание с Матёрой	Валентин Распутин	1976
21	Два капитана	Вениамин Каверин	1944
22	Остров Сахалин	Антон Чехов	1895
23	Вишнёвый сад	Антон Чехов	1904
24	Человек в футляре	Антон Чехов	1898
25	Двенадцать стульев	Илья Ильф, Евгений Петров	1928
26	Золотой телёнок	Илья Ильф, Евгений Петров	1931
27	Три товарища	Эрих Мария Ремарк	1936
28	На западном фронте без перемен	Эрих Мария Ремарк	1929
29	Чёрный обелиск	Эрих Мария Ремарк	1956
30	Архипелаг ГУЛАГ	Александр Солженицын	1973
31	Раковый корпус	Александр Солженицын	1968
32	Один день Ивана Денисовича	Александр Солженицын	1962
33	Плаха	Чингиз Айтматов	1986
34	И дольше века длится день	Чингиз Айтматов	1980
35	Белые одежды	Владимир Дудинцев	1987
36	Не стреляйте в белых лебедей	Борис Васильев	1973
37	А зори здесь тихие	Борис Васильев	1969
38	Звезда	Эммануил Казакевич	1947
39	Русский лес	Леонид Леонов	1953
40	Хождение по мукам	Алексей Толстой	1941
41	Пётр Первый	Алексей Толстой	1934
42	Дон Кихот	Мигель де Сервантес	1605
43	Гамлет	Уильям Шекспир	1603
44	Отелло	Уильям Шекспир	1604
45	Ромео и Джульетта	Уильям Шекспир	1597
46	Фауст	Иоганн Вольфганг Гёте	1808
47	Божественная комедия	Данте Алигьери	1320
48	Старик и море	Эрнест Хемингуэй	1952
49	Прощай, оружие!	Эрнест Хемингуэй	1929
50	1984	Джордж Оруэлл	1949
\.


--
-- TOC entry 4797 (class 0 OID 0)
-- Dependencies: 218
-- Name: Library_full_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."Library_full_id_seq"', 50, true);


--
-- TOC entry 4643 (class 2606 OID 25063)
-- Name: Library_full Library_full_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Library_full"
    ADD CONSTRAINT "Library_full_pkey" PRIMARY KEY (id);


-- Completed on 2025-09-07 15:39:20

--
-- PostgreSQL database dump complete
--

