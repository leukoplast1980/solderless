\ Register names for the STM32G431RB, generated from data/g431rb-registers.json
\ by tools/gen-register-words.py - do not edit by hand, regenerate instead.
\
\ These are the names the Registers view shows, in the language you write.
\ Each constant is the register's ADDRESS, so `RCC_CFGR @` reads it and
\ `RCC_CFGR !` writes it, exactly like the literal addresses in the tour.
\
\ Registers only: every field constant would be some four thousand more words,
\ which is a lot of flash on a 128 KB part.  Run the generator with --fields if
\ you want them.

\ ADC1 starts at $50000000
$50000000 constant ADC1
ADC1 $0 + constant ADC1_ISR
ADC1 $4 + constant ADC1_IER
ADC1 $8 + constant ADC1_CR
ADC1 $C + constant ADC1_CFGR
ADC1 $10 + constant ADC1_CFGR2
ADC1 $14 + constant ADC1_SMPR1
ADC1 $18 + constant ADC1_SMPR2
ADC1 $20 + constant ADC1_TR1
ADC1 $24 + constant ADC1_TR2
ADC1 $28 + constant ADC1_TR3
ADC1 $30 + constant ADC1_SQR1
ADC1 $34 + constant ADC1_SQR2
ADC1 $38 + constant ADC1_SQR3
ADC1 $3C + constant ADC1_SQR4
ADC1 $40 + constant ADC1_DR
ADC1 $4C + constant ADC1_JSQR
ADC1 $60 + constant ADC1_OFR1
ADC1 $64 + constant ADC1_OFR2
ADC1 $68 + constant ADC1_OFR3
ADC1 $6C + constant ADC1_OFR4
ADC1 $80 + constant ADC1_JDR1
ADC1 $84 + constant ADC1_JDR2
ADC1 $88 + constant ADC1_JDR3
ADC1 $8C + constant ADC1_JDR4
ADC1 $A0 + constant ADC1_AWD2CR
ADC1 $A4 + constant ADC1_AWD3CR
ADC1 $B0 + constant ADC1_DIFSEL
ADC1 $B4 + constant ADC1_CALFACT
ADC1 $C0 + constant ADC1_GCOMP

\ ADC12_COMMON starts at $50000300
$50000300 constant ADC12_COMMON
ADC12_COMMON $0 + constant ADC12_COMMON_CSR
ADC12_COMMON $8 + constant ADC12_COMMON_CCR
ADC12_COMMON $C + constant ADC12_COMMON_CDR

\ ADC2 starts at $50000100
$50000100 constant ADC2
ADC2 $0 + constant ADC2_ISR
ADC2 $4 + constant ADC2_IER
ADC2 $8 + constant ADC2_CR
ADC2 $C + constant ADC2_CFGR
ADC2 $10 + constant ADC2_CFGR2
ADC2 $14 + constant ADC2_SMPR1
ADC2 $18 + constant ADC2_SMPR2
ADC2 $20 + constant ADC2_TR1
ADC2 $24 + constant ADC2_TR2
ADC2 $28 + constant ADC2_TR3
ADC2 $30 + constant ADC2_SQR1
ADC2 $34 + constant ADC2_SQR2
ADC2 $38 + constant ADC2_SQR3
ADC2 $3C + constant ADC2_SQR4
ADC2 $40 + constant ADC2_DR
ADC2 $4C + constant ADC2_JSQR
ADC2 $60 + constant ADC2_OFR1
ADC2 $64 + constant ADC2_OFR2
ADC2 $68 + constant ADC2_OFR3
ADC2 $6C + constant ADC2_OFR4
ADC2 $80 + constant ADC2_JDR1
ADC2 $84 + constant ADC2_JDR2
ADC2 $88 + constant ADC2_JDR3
ADC2 $8C + constant ADC2_JDR4
ADC2 $A0 + constant ADC2_AWD2CR
ADC2 $A4 + constant ADC2_AWD3CR
ADC2 $B0 + constant ADC2_DIFSEL
ADC2 $B4 + constant ADC2_CALFACT
ADC2 $C0 + constant ADC2_GCOMP

\ COMP starts at $40010200
$40010200 constant COMP
COMP $0 + constant COMP_C1CSR
COMP $4 + constant COMP_C2CSR
COMP $8 + constant COMP_C3CSR
COMP $C + constant COMP_C4CSR

\ CORDIC starts at $40020C00
$40020C00 constant CORDIC
CORDIC $0 + constant CORDIC_CSR
CORDIC $4 + constant CORDIC_WDATA
CORDIC $8 + constant CORDIC_RDATA

\ CRC starts at $40023000
$40023000 constant CRC
CRC $0 + constant CRC_DR
CRC $4 + constant CRC_IDR
CRC $8 + constant CRC_CR
CRC $10 + constant CRC_INIT
CRC $14 + constant CRC_POL

\ CRS starts at $40002000
$40002000 constant CRS
CRS $0 + constant CRS_CR
CRS $4 + constant CRS_CFGR
CRS $8 + constant CRS_ISR
CRS $C + constant CRS_ICR

\ DAC1 starts at $50000800
$50000800 constant DAC1
DAC1 $0 + constant DAC1_CR
DAC1 $4 + constant DAC1_SWTRGR
DAC1 $8 + constant DAC1_DHR12R1
DAC1 $C + constant DAC1_DHR12L1
DAC1 $10 + constant DAC1_DHR8R1
DAC1 $14 + constant DAC1_DHR12R2
DAC1 $18 + constant DAC1_DHR12L2
DAC1 $1C + constant DAC1_DHR8R2
DAC1 $20 + constant DAC1_DHR12RD
DAC1 $24 + constant DAC1_DHR12LD
DAC1 $28 + constant DAC1_DHR8RD
DAC1 $2C + constant DAC1_DOR1
DAC1 $30 + constant DAC1_DOR2
DAC1 $34 + constant DAC1_SR
DAC1 $38 + constant DAC1_CCR
DAC1 $3C + constant DAC1_MCR
DAC1 $40 + constant DAC1_SHSR1
DAC1 $44 + constant DAC1_SHSR2
DAC1 $48 + constant DAC1_SHHR
DAC1 $4C + constant DAC1_SHRR
DAC1 $58 + constant DAC1_STR1
DAC1 $5C + constant DAC1_STR2
DAC1 $60 + constant DAC1_STMODR

\ DAC3 starts at $50001000
$50001000 constant DAC3
DAC3 $0 + constant DAC3_CR
DAC3 $4 + constant DAC3_SWTRGR
DAC3 $8 + constant DAC3_DHR12R1
DAC3 $C + constant DAC3_DHR12L1
DAC3 $10 + constant DAC3_DHR8R1
DAC3 $14 + constant DAC3_DHR12R2
DAC3 $18 + constant DAC3_DHR12L2
DAC3 $1C + constant DAC3_DHR8R2
DAC3 $20 + constant DAC3_DHR12RD
DAC3 $24 + constant DAC3_DHR12LD
DAC3 $28 + constant DAC3_DHR8RD
DAC3 $2C + constant DAC3_DOR1
DAC3 $30 + constant DAC3_DOR2
DAC3 $34 + constant DAC3_SR
DAC3 $38 + constant DAC3_CCR
DAC3 $3C + constant DAC3_MCR
DAC3 $40 + constant DAC3_SHSR1
DAC3 $44 + constant DAC3_SHSR2
DAC3 $48 + constant DAC3_SHHR
DAC3 $4C + constant DAC3_SHRR
DAC3 $58 + constant DAC3_STR1
DAC3 $5C + constant DAC3_STR2
DAC3 $60 + constant DAC3_STMODR

\ DBGMCU starts at $E0042000
$E0042000 constant DBGMCU
DBGMCU $0 + constant DBGMCU_IDCODE
DBGMCU $4 + constant DBGMCU_CR
DBGMCU $8 + constant DBGMCU_APB1L_FZ
DBGMCU $C + constant DBGMCU_APB1H_FZ
DBGMCU $10 + constant DBGMCU_APB2_FZ

\ DMA1 starts at $40020000
$40020000 constant DMA1
DMA1 $0 + constant DMA1_ISR
DMA1 $4 + constant DMA1_IFCR
DMA1 $8 + constant DMA1_CCR1
DMA1 $C + constant DMA1_CNDTR1
DMA1 $10 + constant DMA1_CPAR1
DMA1 $14 + constant DMA1_CMAR1
DMA1 $1C + constant DMA1_CCR2
DMA1 $20 + constant DMA1_CNDTR2
DMA1 $24 + constant DMA1_CPAR2
DMA1 $28 + constant DMA1_CMAR2
DMA1 $30 + constant DMA1_CCR3
DMA1 $34 + constant DMA1_CNDTR3
DMA1 $38 + constant DMA1_CPAR3
DMA1 $3C + constant DMA1_CMAR3
DMA1 $44 + constant DMA1_CCR4
DMA1 $48 + constant DMA1_CNDTR4
DMA1 $4C + constant DMA1_CPAR4
DMA1 $50 + constant DMA1_CMAR4
DMA1 $58 + constant DMA1_CCR5
DMA1 $5C + constant DMA1_CNDTR5
DMA1 $60 + constant DMA1_CPAR5
DMA1 $64 + constant DMA1_CMAR5
DMA1 $6C + constant DMA1_CCR6
DMA1 $70 + constant DMA1_CNDTR6
DMA1 $74 + constant DMA1_CPAR6
DMA1 $78 + constant DMA1_CMAR6
DMA1 $80 + constant DMA1_CCR7
DMA1 $84 + constant DMA1_CNDTR7
DMA1 $88 + constant DMA1_CPAR7
DMA1 $8C + constant DMA1_CMAR7
DMA1 $94 + constant DMA1_CCR8
DMA1 $98 + constant DMA1_CNDTR8
DMA1 $9C + constant DMA1_CPAR8
DMA1 $A0 + constant DMA1_CMAR8

\ DMA2 starts at $40020400
$40020400 constant DMA2
DMA2 $0 + constant DMA2_ISR
DMA2 $4 + constant DMA2_IFCR
DMA2 $8 + constant DMA2_CCR1
DMA2 $C + constant DMA2_CNDTR1
DMA2 $10 + constant DMA2_CPAR1
DMA2 $14 + constant DMA2_CMAR1
DMA2 $1C + constant DMA2_CCR2
DMA2 $20 + constant DMA2_CNDTR2
DMA2 $24 + constant DMA2_CPAR2
DMA2 $28 + constant DMA2_CMAR2
DMA2 $30 + constant DMA2_CCR3
DMA2 $34 + constant DMA2_CNDTR3
DMA2 $38 + constant DMA2_CPAR3
DMA2 $3C + constant DMA2_CMAR3
DMA2 $44 + constant DMA2_CCR4
DMA2 $48 + constant DMA2_CNDTR4
DMA2 $4C + constant DMA2_CPAR4
DMA2 $50 + constant DMA2_CMAR4
DMA2 $58 + constant DMA2_CCR5
DMA2 $5C + constant DMA2_CNDTR5
DMA2 $60 + constant DMA2_CPAR5
DMA2 $64 + constant DMA2_CMAR5
DMA2 $6C + constant DMA2_CCR6
DMA2 $70 + constant DMA2_CNDTR6
DMA2 $74 + constant DMA2_CPAR6
DMA2 $78 + constant DMA2_CMAR6
DMA2 $80 + constant DMA2_CCR7
DMA2 $84 + constant DMA2_CNDTR7
DMA2 $88 + constant DMA2_CPAR7
DMA2 $8C + constant DMA2_CMAR7
DMA2 $94 + constant DMA2_CCR8
DMA2 $98 + constant DMA2_CNDTR8
DMA2 $9C + constant DMA2_CPAR8
DMA2 $A0 + constant DMA2_CMAR8

\ DMAMUX1 starts at $40020800
$40020800 constant DMAMUX1
DMAMUX1 $0 + constant DMAMUX1_C0CR
DMAMUX1 $4 + constant DMAMUX1_C1CR
DMAMUX1 $8 + constant DMAMUX1_C2CR
DMAMUX1 $C + constant DMAMUX1_C3CR
DMAMUX1 $10 + constant DMAMUX1_C4CR
DMAMUX1 $14 + constant DMAMUX1_C5CR
DMAMUX1 $18 + constant DMAMUX1_C6CR
DMAMUX1 $1C + constant DMAMUX1_C7CR
DMAMUX1 $20 + constant DMAMUX1_C8CR
DMAMUX1 $24 + constant DMAMUX1_C9CR
DMAMUX1 $28 + constant DMAMUX1_C10CR
DMAMUX1 $2C + constant DMAMUX1_C11CR
DMAMUX1 $30 + constant DMAMUX1_C12CR
DMAMUX1 $34 + constant DMAMUX1_C13CR
DMAMUX1 $38 + constant DMAMUX1_C14CR
DMAMUX1 $3C + constant DMAMUX1_C15CR
DMAMUX1 $80 + constant DMAMUX1_CSR
DMAMUX1 $84 + constant DMAMUX1_CFR
DMAMUX1 $100 + constant DMAMUX1_RG0CR
DMAMUX1 $104 + constant DMAMUX1_RG1CR
DMAMUX1 $108 + constant DMAMUX1_RG2CR
DMAMUX1 $10C + constant DMAMUX1_RG3CR
DMAMUX1 $140 + constant DMAMUX1_RGSR
DMAMUX1 $144 + constant DMAMUX1_RGCFR

\ EXTI starts at $40010400
$40010400 constant EXTI
EXTI $0 + constant EXTI_IMR1
EXTI $4 + constant EXTI_EMR1
EXTI $8 + constant EXTI_RTSR1
EXTI $C + constant EXTI_FTSR1
EXTI $10 + constant EXTI_SWIER1
EXTI $14 + constant EXTI_PR1
EXTI $20 + constant EXTI_IMR2
EXTI $24 + constant EXTI_EMR2
EXTI $28 + constant EXTI_RTSR2
EXTI $2C + constant EXTI_FTSR2
EXTI $30 + constant EXTI_SWIER2
EXTI $34 + constant EXTI_PR2

\ FDCAN1 starts at $40006400
$40006400 constant FDCAN1
FDCAN1 $0 + constant FDCAN1_CREL
FDCAN1 $4 + constant FDCAN1_ENDN
FDCAN1 $C + constant FDCAN1_DBTP
FDCAN1 $10 + constant FDCAN1_TEST
FDCAN1 $14 + constant FDCAN1_RWD
FDCAN1 $18 + constant FDCAN1_CCCR
FDCAN1 $1C + constant FDCAN1_NBTP
FDCAN1 $20 + constant FDCAN1_TSCC
FDCAN1 $24 + constant FDCAN1_TSCV
FDCAN1 $28 + constant FDCAN1_TOCC
FDCAN1 $2C + constant FDCAN1_TOCV
FDCAN1 $40 + constant FDCAN1_ECR
FDCAN1 $44 + constant FDCAN1_PSR
FDCAN1 $48 + constant FDCAN1_TDCR
FDCAN1 $50 + constant FDCAN1_IR
FDCAN1 $54 + constant FDCAN1_IE
FDCAN1 $58 + constant FDCAN1_ILS
FDCAN1 $5C + constant FDCAN1_ILE
FDCAN1 $80 + constant FDCAN1_RXGFC
FDCAN1 $84 + constant FDCAN1_XIDAM
FDCAN1 $88 + constant FDCAN1_HPMS
FDCAN1 $90 + constant FDCAN1_RXF0S
FDCAN1 $94 + constant FDCAN1_RXF0A
FDCAN1 $98 + constant FDCAN1_RXF1S
FDCAN1 $9C + constant FDCAN1_RXF1A
FDCAN1 $C0 + constant FDCAN1_TXBC
FDCAN1 $C4 + constant FDCAN1_TXFQS
FDCAN1 $C8 + constant FDCAN1_TXBRP
FDCAN1 $CC + constant FDCAN1_TXBAR
FDCAN1 $D0 + constant FDCAN1_TXBCR
FDCAN1 $D4 + constant FDCAN1_TXBTO
FDCAN1 $D8 + constant FDCAN1_TXBCF
FDCAN1 $DC + constant FDCAN1_TXBTIE
FDCAN1 $E0 + constant FDCAN1_TXBCIE
FDCAN1 $E4 + constant FDCAN1_TXEFS
FDCAN1 $E8 + constant FDCAN1_TXEFA
FDCAN1 $100 + constant FDCAN1_CKDIV

\ FDCANRAM1 starts at $4000A400
$4000A400 constant FDCANRAM1
FDCANRAM1 $0 + constant FDCANRAM1_CREL
FDCANRAM1 $4 + constant FDCANRAM1_ENDN
FDCANRAM1 $C + constant FDCANRAM1_DBTP
FDCANRAM1 $10 + constant FDCANRAM1_TEST
FDCANRAM1 $14 + constant FDCANRAM1_RWD
FDCANRAM1 $18 + constant FDCANRAM1_CCCR
FDCANRAM1 $1C + constant FDCANRAM1_NBTP
FDCANRAM1 $20 + constant FDCANRAM1_TSCC
FDCANRAM1 $24 + constant FDCANRAM1_TSCV
FDCANRAM1 $28 + constant FDCANRAM1_TOCC
FDCANRAM1 $2C + constant FDCANRAM1_TOCV
FDCANRAM1 $40 + constant FDCANRAM1_ECR
FDCANRAM1 $44 + constant FDCANRAM1_PSR
FDCANRAM1 $48 + constant FDCANRAM1_TDCR
FDCANRAM1 $50 + constant FDCANRAM1_IR
FDCANRAM1 $54 + constant FDCANRAM1_IE
FDCANRAM1 $58 + constant FDCANRAM1_ILS
FDCANRAM1 $5C + constant FDCANRAM1_ILE
FDCANRAM1 $80 + constant FDCANRAM1_RXGFC
FDCANRAM1 $84 + constant FDCANRAM1_XIDAM
FDCANRAM1 $88 + constant FDCANRAM1_HPMS
FDCANRAM1 $90 + constant FDCANRAM1_RXF0S
FDCANRAM1 $94 + constant FDCANRAM1_RXF0A
FDCANRAM1 $98 + constant FDCANRAM1_RXF1S
FDCANRAM1 $9C + constant FDCANRAM1_RXF1A
FDCANRAM1 $C0 + constant FDCANRAM1_TXBC
FDCANRAM1 $C4 + constant FDCANRAM1_TXFQS
FDCANRAM1 $C8 + constant FDCANRAM1_TXBRP
FDCANRAM1 $CC + constant FDCANRAM1_TXBAR
FDCANRAM1 $D0 + constant FDCANRAM1_TXBCR
FDCANRAM1 $D4 + constant FDCANRAM1_TXBTO
FDCANRAM1 $D8 + constant FDCANRAM1_TXBCF
FDCANRAM1 $DC + constant FDCANRAM1_TXBTIE
FDCANRAM1 $E0 + constant FDCANRAM1_TXBCIE
FDCANRAM1 $E4 + constant FDCANRAM1_TXEFS
FDCANRAM1 $E8 + constant FDCANRAM1_TXEFA
FDCANRAM1 $100 + constant FDCANRAM1_CKDIV

\ FLASH starts at $40022000
$40022000 constant FLASH
FLASH $0 + constant FLASH_ACR
FLASH $4 + constant FLASH_PDKEYR
FLASH $8 + constant FLASH_KEYR
FLASH $C + constant FLASH_OPTKEYR
FLASH $10 + constant FLASH_SR
FLASH $14 + constant FLASH_CR
FLASH $18 + constant FLASH_ECCR
FLASH $20 + constant FLASH_OPTR
FLASH $24 + constant FLASH_PCROP1SR
FLASH $28 + constant FLASH_PCROP1ER
FLASH $2C + constant FLASH_WRP1AR
FLASH $30 + constant FLASH_WRP1BR
FLASH $70 + constant FLASH_SEC1R

\ FMAC starts at $40021400
$40021400 constant FMAC
FMAC $0 + constant FMAC_X1BUFCFG
FMAC $4 + constant FMAC_X2BUFCFG
FMAC $8 + constant FMAC_YBUFCFG
FMAC $C + constant FMAC_PARAM
FMAC $10 + constant FMAC_CR
FMAC $14 + constant FMAC_SR
FMAC $18 + constant FMAC_WDATA
FMAC $1C + constant FMAC_RDATA

\ GPIOA starts at $48000000
$48000000 constant GPIOA
GPIOA $0 + constant GPIOA_MODER
GPIOA $4 + constant GPIOA_OTYPER
GPIOA $8 + constant GPIOA_OSPEEDR
GPIOA $C + constant GPIOA_PUPDR
GPIOA $10 + constant GPIOA_IDR
GPIOA $14 + constant GPIOA_ODR
GPIOA $18 + constant GPIOA_BSRR
GPIOA $1C + constant GPIOA_LCKR
GPIOA $20 + constant GPIOA_AFRL
GPIOA $24 + constant GPIOA_AFRH
GPIOA $28 + constant GPIOA_BRR

\ GPIOB starts at $48000400
$48000400 constant GPIOB
GPIOB $0 + constant GPIOB_MODER
GPIOB $4 + constant GPIOB_OTYPER
GPIOB $8 + constant GPIOB_OSPEEDR
GPIOB $C + constant GPIOB_PUPDR
GPIOB $10 + constant GPIOB_IDR
GPIOB $14 + constant GPIOB_ODR
GPIOB $18 + constant GPIOB_BSRR
GPIOB $1C + constant GPIOB_LCKR
GPIOB $20 + constant GPIOB_AFRL
GPIOB $24 + constant GPIOB_AFRH
GPIOB $28 + constant GPIOB_BRR

\ GPIOC starts at $48000800
$48000800 constant GPIOC
GPIOC $0 + constant GPIOC_MODER
GPIOC $4 + constant GPIOC_OTYPER
GPIOC $8 + constant GPIOC_OSPEEDR
GPIOC $C + constant GPIOC_PUPDR
GPIOC $10 + constant GPIOC_IDR
GPIOC $14 + constant GPIOC_ODR
GPIOC $18 + constant GPIOC_BSRR
GPIOC $1C + constant GPIOC_LCKR
GPIOC $20 + constant GPIOC_AFRL
GPIOC $24 + constant GPIOC_AFRH
GPIOC $28 + constant GPIOC_BRR

\ GPIOD starts at $48000C00
$48000C00 constant GPIOD
GPIOD $0 + constant GPIOD_MODER
GPIOD $4 + constant GPIOD_OTYPER
GPIOD $8 + constant GPIOD_OSPEEDR
GPIOD $C + constant GPIOD_PUPDR
GPIOD $10 + constant GPIOD_IDR
GPIOD $14 + constant GPIOD_ODR
GPIOD $18 + constant GPIOD_BSRR
GPIOD $1C + constant GPIOD_LCKR
GPIOD $20 + constant GPIOD_AFRL
GPIOD $24 + constant GPIOD_AFRH
GPIOD $28 + constant GPIOD_BRR

\ GPIOE starts at $48001000
$48001000 constant GPIOE
GPIOE $0 + constant GPIOE_MODER
GPIOE $4 + constant GPIOE_OTYPER
GPIOE $8 + constant GPIOE_OSPEEDR
GPIOE $C + constant GPIOE_PUPDR
GPIOE $10 + constant GPIOE_IDR
GPIOE $14 + constant GPIOE_ODR
GPIOE $18 + constant GPIOE_BSRR
GPIOE $1C + constant GPIOE_LCKR
GPIOE $20 + constant GPIOE_AFRL
GPIOE $24 + constant GPIOE_AFRH
GPIOE $28 + constant GPIOE_BRR

\ GPIOF starts at $48001400
$48001400 constant GPIOF
GPIOF $0 + constant GPIOF_MODER
GPIOF $4 + constant GPIOF_OTYPER
GPIOF $8 + constant GPIOF_OSPEEDR
GPIOF $C + constant GPIOF_PUPDR
GPIOF $10 + constant GPIOF_IDR
GPIOF $14 + constant GPIOF_ODR
GPIOF $18 + constant GPIOF_BSRR
GPIOF $1C + constant GPIOF_LCKR
GPIOF $20 + constant GPIOF_AFRL
GPIOF $24 + constant GPIOF_AFRH
GPIOF $28 + constant GPIOF_BRR

\ GPIOG starts at $48001800
$48001800 constant GPIOG
GPIOG $0 + constant GPIOG_MODER
GPIOG $4 + constant GPIOG_OTYPER
GPIOG $8 + constant GPIOG_OSPEEDR
GPIOG $C + constant GPIOG_PUPDR
GPIOG $10 + constant GPIOG_IDR
GPIOG $14 + constant GPIOG_ODR
GPIOG $18 + constant GPIOG_BSRR
GPIOG $1C + constant GPIOG_LCKR
GPIOG $20 + constant GPIOG_AFRL
GPIOG $24 + constant GPIOG_AFRH
GPIOG $28 + constant GPIOG_BRR

\ I2C1 starts at $40005400
$40005400 constant I2C1
I2C1 $0 + constant I2C1_CR1
I2C1 $4 + constant I2C1_CR2
I2C1 $8 + constant I2C1_OAR1
I2C1 $C + constant I2C1_OAR2
I2C1 $10 + constant I2C1_TIMINGR
I2C1 $14 + constant I2C1_TIMEOUTR
I2C1 $18 + constant I2C1_ISR
I2C1 $1C + constant I2C1_ICR
I2C1 $20 + constant I2C1_PECR
I2C1 $24 + constant I2C1_RXDR
I2C1 $28 + constant I2C1_TXDR

\ I2C2 starts at $40005800
$40005800 constant I2C2
I2C2 $0 + constant I2C2_CR1
I2C2 $4 + constant I2C2_CR2
I2C2 $8 + constant I2C2_OAR1
I2C2 $C + constant I2C2_OAR2
I2C2 $10 + constant I2C2_TIMINGR
I2C2 $14 + constant I2C2_TIMEOUTR
I2C2 $18 + constant I2C2_ISR
I2C2 $1C + constant I2C2_ICR
I2C2 $20 + constant I2C2_PECR
I2C2 $24 + constant I2C2_RXDR
I2C2 $28 + constant I2C2_TXDR

\ I2C3 starts at $40007800
$40007800 constant I2C3
I2C3 $0 + constant I2C3_CR1
I2C3 $4 + constant I2C3_CR2
I2C3 $8 + constant I2C3_OAR1
I2C3 $C + constant I2C3_OAR2
I2C3 $10 + constant I2C3_TIMINGR
I2C3 $14 + constant I2C3_TIMEOUTR
I2C3 $18 + constant I2C3_ISR
I2C3 $1C + constant I2C3_ICR
I2C3 $20 + constant I2C3_PECR
I2C3 $24 + constant I2C3_RXDR
I2C3 $28 + constant I2C3_TXDR

\ IWDG starts at $40003000
$40003000 constant IWDG
IWDG $0 + constant IWDG_KR
IWDG $4 + constant IWDG_PR
IWDG $8 + constant IWDG_RLR
IWDG $C + constant IWDG_SR
IWDG $10 + constant IWDG_WINR

\ LPTIM1 starts at $40007C00
$40007C00 constant LPTIM1
LPTIM1 $0 + constant LPTIM1_ISR
LPTIM1 $4 + constant LPTIM1_ICR
LPTIM1 $8 + constant LPTIM1_IER
LPTIM1 $C + constant LPTIM1_CFGR
LPTIM1 $10 + constant LPTIM1_CR
LPTIM1 $14 + constant LPTIM1_CMP
LPTIM1 $18 + constant LPTIM1_ARR
LPTIM1 $1C + constant LPTIM1_CNT
LPTIM1 $20 + constant LPTIM1_OR

\ LPUART1 starts at $40008000
$40008000 constant LPUART1
LPUART1 $0 + constant LPUART1_CR1
LPUART1 $4 + constant LPUART1_CR2
LPUART1 $8 + constant LPUART1_CR3
LPUART1 $C + constant LPUART1_BRR
LPUART1 $18 + constant LPUART1_RQR
LPUART1 $1C + constant LPUART1_ISR
LPUART1 $20 + constant LPUART1_ICR
LPUART1 $24 + constant LPUART1_RDR
LPUART1 $28 + constant LPUART1_TDR
LPUART1 $2C + constant LPUART1_PRESC

\ NVIC starts at $E000E100
$E000E100 constant NVIC
NVIC $0 + constant NVIC_ISER0
NVIC $4 + constant NVIC_ISER1
NVIC $8 + constant NVIC_ISER2
NVIC $C + constant NVIC_ISER3
NVIC $80 + constant NVIC_ICER0
NVIC $84 + constant NVIC_ICER1
NVIC $88 + constant NVIC_ICER2
NVIC $8C + constant NVIC_ICER3
NVIC $100 + constant NVIC_ISPR0
NVIC $104 + constant NVIC_ISPR1
NVIC $108 + constant NVIC_ISPR2
NVIC $10C + constant NVIC_ISPR3
NVIC $180 + constant NVIC_ICPR0
NVIC $184 + constant NVIC_ICPR1
NVIC $188 + constant NVIC_ICPR2
NVIC $18C + constant NVIC_ICPR3
NVIC $200 + constant NVIC_IABR0
NVIC $204 + constant NVIC_IABR1
NVIC $208 + constant NVIC_IABR2
NVIC $20C + constant NVIC_IABR3
NVIC $300 + constant NVIC_IPR0
NVIC $304 + constant NVIC_IPR1
NVIC $308 + constant NVIC_IPR2
NVIC $30C + constant NVIC_IPR3
NVIC $310 + constant NVIC_IPR4
NVIC $314 + constant NVIC_IPR5
NVIC $318 + constant NVIC_IPR6
NVIC $31C + constant NVIC_IPR7
NVIC $320 + constant NVIC_IPR8
NVIC $324 + constant NVIC_IPR9
NVIC $328 + constant NVIC_IPR10
NVIC $32C + constant NVIC_IPR11
NVIC $330 + constant NVIC_IPR12
NVIC $334 + constant NVIC_IPR13
NVIC $338 + constant NVIC_IPR14
NVIC $33C + constant NVIC_IPR15
NVIC $340 + constant NVIC_IPR16
NVIC $344 + constant NVIC_IPR17
NVIC $348 + constant NVIC_IPR18
NVIC $34C + constant NVIC_IPR19
NVIC $350 + constant NVIC_IPR20
NVIC $354 + constant NVIC_IPR21
NVIC $358 + constant NVIC_IPR22
NVIC $35C + constant NVIC_IPR23
NVIC $360 + constant NVIC_IPR24
NVIC $364 + constant NVIC_IPR25

\ OPAMP starts at $40010300
$40010300 constant OPAMP
OPAMP $0 + constant OPAMP_OPAMP1_CSR
OPAMP $4 + constant OPAMP_OPAMP2_CSR
OPAMP $8 + constant OPAMP_OPAMP3_CSR
OPAMP $18 + constant OPAMP_OPAMP1_TCMR
OPAMP $1C + constant OPAMP_OPAMP2_TCMR
OPAMP $20 + constant OPAMP_OPAMP3_TCMR

\ PWR starts at $40007000
$40007000 constant PWR
PWR $0 + constant PWR_CR1
PWR $4 + constant PWR_CR2
PWR $8 + constant PWR_CR3
PWR $C + constant PWR_CR4
PWR $10 + constant PWR_SR1
PWR $14 + constant PWR_SR2
PWR $18 + constant PWR_SCR
PWR $20 + constant PWR_PUCRA
PWR $24 + constant PWR_PDCRA
PWR $28 + constant PWR_PUCRB
PWR $2C + constant PWR_PDCRB
PWR $30 + constant PWR_PUCRC
PWR $34 + constant PWR_PDCRC
PWR $38 + constant PWR_PUCRD
PWR $3C + constant PWR_PDCRD
PWR $40 + constant PWR_PUCRE
PWR $44 + constant PWR_PDCRE
PWR $48 + constant PWR_PUCRF
PWR $4C + constant PWR_PDCRF
PWR $50 + constant PWR_PUCRG
PWR $54 + constant PWR_PDCRG
PWR $80 + constant PWR_CR5

\ RCC starts at $40021000
$40021000 constant RCC
RCC $0 + constant RCC_CR
RCC $4 + constant RCC_ICSCR
RCC $8 + constant RCC_CFGR
RCC $C + constant RCC_PLLCFGR
RCC $18 + constant RCC_CIER
RCC $1C + constant RCC_CIFR
RCC $20 + constant RCC_CICR
RCC $28 + constant RCC_AHB1RSTR
RCC $2C + constant RCC_AHB2RSTR
RCC $30 + constant RCC_AHB3RSTR
RCC $38 + constant RCC_APB1RSTR1
RCC $3C + constant RCC_APB1RSTR2
RCC $40 + constant RCC_APB2RSTR
RCC $48 + constant RCC_AHB1ENR
RCC $4C + constant RCC_AHB2ENR
RCC $50 + constant RCC_AHB3ENR
RCC $58 + constant RCC_APB1ENR1
RCC $5C + constant RCC_APB1ENR2
RCC $60 + constant RCC_APB2ENR
RCC $68 + constant RCC_AHB1SMENR
RCC $6C + constant RCC_AHB2SMENR
RCC $70 + constant RCC_AHB3SMENR
RCC $78 + constant RCC_APB1SMENR1
RCC $7C + constant RCC_APB1SMENR2
RCC $80 + constant RCC_APB2SMENR
RCC $88 + constant RCC_CCIPR
RCC $90 + constant RCC_BDCR
RCC $94 + constant RCC_CSR
RCC $98 + constant RCC_CRRCR
RCC $9C + constant RCC_CCIPR2

\ RNG starts at $50060800
$50060800 constant RNG
RNG $0 + constant RNG_CR
RNG $4 + constant RNG_SR
RNG $8 + constant RNG_DR

\ RTC starts at $40002800
$40002800 constant RTC
RTC $0 + constant RTC_TR
RTC $4 + constant RTC_DR
RTC $8 + constant RTC_SSR
RTC $C + constant RTC_ICSR
RTC $10 + constant RTC_PRER
RTC $14 + constant RTC_WUTR
RTC $18 + constant RTC_CR
RTC $24 + constant RTC_WPR
RTC $28 + constant RTC_CALR
RTC $2C + constant RTC_SHIFTR
RTC $30 + constant RTC_TSTR
RTC $34 + constant RTC_TSDR
RTC $38 + constant RTC_TSSSR
RTC $40 + constant RTC_ALRMAR
RTC $44 + constant RTC_ALRMASSR
RTC $48 + constant RTC_ALRMBR
RTC $4C + constant RTC_ALRMBSSR
RTC $50 + constant RTC_SR
RTC $54 + constant RTC_MISR
RTC $5C + constant RTC_SCR

\ SAI1 starts at $40015400
$40015400 constant SAI1
SAI1 $4 + constant SAI1_ACR1
SAI1 $8 + constant SAI1_ACR2
SAI1 $C + constant SAI1_AFRCR
SAI1 $10 + constant SAI1_ASLOTR
SAI1 $14 + constant SAI1_AIM
SAI1 $18 + constant SAI1_ASR
SAI1 $1C + constant SAI1_ACLRFR
SAI1 $20 + constant SAI1_ADR
SAI1 $24 + constant SAI1_BCR1
SAI1 $28 + constant SAI1_BCR2
SAI1 $2C + constant SAI1_BFRCR
SAI1 $30 + constant SAI1_BSLOTR
SAI1 $34 + constant SAI1_BIM
SAI1 $38 + constant SAI1_BSR
SAI1 $3C + constant SAI1_BCLRFR
SAI1 $40 + constant SAI1_BDR
SAI1 $44 + constant SAI1_PDMCR
SAI1 $48 + constant SAI1_PDMDLY

\ SCB starts at $E000ED00
$E000ED00 constant SCB
SCB $0 + constant SCB_CPUID
SCB $4 + constant SCB_ICSR
SCB $8 + constant SCB_VTOR
SCB $C + constant SCB_AIRCR
SCB $10 + constant SCB_SCR
SCB $14 + constant SCB_CCR
SCB $18 + constant SCB_SHPR1
SCB $1C + constant SCB_SHPR2
SCB $20 + constant SCB_SHPR3
SCB $24 + constant SCB_SHCSR
SCB $28 + constant SCB_CFSR
SCB $2C + constant SCB_HFSR
SCB $34 + constant SCB_MMFAR
SCB $38 + constant SCB_BFAR
SCB $3C + constant SCB_AFSR
SCB $88 + constant SCB_CPACR

\ SPI1 starts at $40013000
$40013000 constant SPI1
SPI1 $0 + constant SPI1_CR1
SPI1 $4 + constant SPI1_CR2
SPI1 $8 + constant SPI1_SR
SPI1 $C + constant SPI1_DR
SPI1 $10 + constant SPI1_CRCPR
SPI1 $14 + constant SPI1_RXCRCR
SPI1 $18 + constant SPI1_TXCRCR
SPI1 $1C + constant SPI1_I2SCFGR
SPI1 $20 + constant SPI1_I2SPR

\ SPI2 starts at $40003800
$40003800 constant SPI2
SPI2 $0 + constant SPI2_CR1
SPI2 $4 + constant SPI2_CR2
SPI2 $8 + constant SPI2_SR
SPI2 $C + constant SPI2_DR
SPI2 $10 + constant SPI2_CRCPR
SPI2 $14 + constant SPI2_RXCRCR
SPI2 $18 + constant SPI2_TXCRCR
SPI2 $1C + constant SPI2_I2SCFGR
SPI2 $20 + constant SPI2_I2SPR

\ SPI3 starts at $40003C00
$40003C00 constant SPI3
SPI3 $0 + constant SPI3_CR1
SPI3 $4 + constant SPI3_CR2
SPI3 $8 + constant SPI3_SR
SPI3 $C + constant SPI3_DR
SPI3 $10 + constant SPI3_CRCPR
SPI3 $14 + constant SPI3_RXCRCR
SPI3 $18 + constant SPI3_TXCRCR
SPI3 $1C + constant SPI3_I2SCFGR
SPI3 $20 + constant SPI3_I2SPR

\ SYSCFG starts at $40010000
$40010000 constant SYSCFG
SYSCFG $0 + constant SYSCFG_MEMRMP
SYSCFG $4 + constant SYSCFG_CFGR1
SYSCFG $8 + constant SYSCFG_EXTICR1
SYSCFG $C + constant SYSCFG_EXTICR2
SYSCFG $10 + constant SYSCFG_EXTICR3
SYSCFG $14 + constant SYSCFG_EXTICR4
SYSCFG $18 + constant SYSCFG_SCSR
SYSCFG $1C + constant SYSCFG_CFGR2
SYSCFG $20 + constant SYSCFG_SWPR
SYSCFG $24 + constant SYSCFG_SKR

\ SysTick starts at $E000E010
$E000E010 constant SysTick
SysTick $0 + constant SysTick_CTRL
SysTick $4 + constant SysTick_LOAD
SysTick $8 + constant SysTick_VAL
SysTick $C + constant SysTick_CALIB

\ TAMP starts at $40002400
$40002400 constant TAMP
TAMP $0 + constant TAMP_CR1
TAMP $4 + constant TAMP_CR2
TAMP $C + constant TAMP_FLTCR
TAMP $2C + constant TAMP_IER
TAMP $30 + constant TAMP_SR
TAMP $34 + constant TAMP_MISR
TAMP $3C + constant TAMP_SCR
TAMP $100 + constant TAMP_BKP0R
TAMP $104 + constant TAMP_BKP1R
TAMP $108 + constant TAMP_BKP2R
TAMP $10C + constant TAMP_BKP3R
TAMP $110 + constant TAMP_BKP4R
TAMP $114 + constant TAMP_BKP5R
TAMP $118 + constant TAMP_BKP6R
TAMP $11C + constant TAMP_BKP7R
TAMP $120 + constant TAMP_BKP8R
TAMP $124 + constant TAMP_BKP9R
TAMP $128 + constant TAMP_BKP10R
TAMP $12C + constant TAMP_BKP11R
TAMP $130 + constant TAMP_BKP12R
TAMP $134 + constant TAMP_BKP13R
TAMP $138 + constant TAMP_BKP14R
TAMP $13C + constant TAMP_BKP15R
TAMP $140 + constant TAMP_BKP16R
TAMP $144 + constant TAMP_BKP17R
TAMP $148 + constant TAMP_BKP18R
TAMP $14C + constant TAMP_BKP19R
TAMP $150 + constant TAMP_BKP20R
TAMP $154 + constant TAMP_BKP21R
TAMP $158 + constant TAMP_BKP22R
TAMP $15C + constant TAMP_BKP23R
TAMP $160 + constant TAMP_BKP24R
TAMP $164 + constant TAMP_BKP25R
TAMP $168 + constant TAMP_BKP26R
TAMP $16C + constant TAMP_BKP27R
TAMP $170 + constant TAMP_BKP28R
TAMP $174 + constant TAMP_BKP29R
TAMP $178 + constant TAMP_BKP30R
TAMP $17C + constant TAMP_BKP31R

\ TIM1 starts at $40012C00
$40012C00 constant TIM1
TIM1 $0 + constant TIM1_CR1
TIM1 $4 + constant TIM1_CR2
TIM1 $8 + constant TIM1_SMCR
TIM1 $C + constant TIM1_DIER
TIM1 $10 + constant TIM1_SR
TIM1 $14 + constant TIM1_EGR
TIM1 $18 + constant TIM1_CCMR1_Output
TIM1 $18 + constant TIM1_CCMR1_Input
TIM1 $1C + constant TIM1_CCMR2_Output
TIM1 $1C + constant TIM1_CCMR2_Input
TIM1 $20 + constant TIM1_CCER
TIM1 $24 + constant TIM1_CNT
TIM1 $28 + constant TIM1_PSC
TIM1 $2C + constant TIM1_ARR
TIM1 $30 + constant TIM1_RCR
TIM1 $34 + constant TIM1_CCR1
TIM1 $38 + constant TIM1_CCR2
TIM1 $3C + constant TIM1_CCR3
TIM1 $40 + constant TIM1_CCR4
TIM1 $44 + constant TIM1_BDTR
TIM1 $48 + constant TIM1_CCR5
TIM1 $4C + constant TIM1_CCR6
TIM1 $50 + constant TIM1_CCMR3_Output
TIM1 $54 + constant TIM1_DTR2
TIM1 $58 + constant TIM1_ECR
TIM1 $5C + constant TIM1_TISEL
TIM1 $60 + constant TIM1_AF1
TIM1 $64 + constant TIM1_AF2
TIM1 $3DC + constant TIM1_DCR
TIM1 $3E0 + constant TIM1_DMAR

\ TIM15 starts at $40014000
$40014000 constant TIM15
TIM15 $0 + constant TIM15_CR1
TIM15 $4 + constant TIM15_CR2
TIM15 $8 + constant TIM15_SMCR
TIM15 $C + constant TIM15_DIER
TIM15 $10 + constant TIM15_SR
TIM15 $14 + constant TIM15_EGR
TIM15 $18 + constant TIM15_CCMR1_Output
TIM15 $18 + constant TIM15_CCMR1_Input
TIM15 $20 + constant TIM15_CCER
TIM15 $24 + constant TIM15_CNT
TIM15 $28 + constant TIM15_PSC
TIM15 $2C + constant TIM15_ARR
TIM15 $30 + constant TIM15_RCR
TIM15 $34 + constant TIM15_CCR1
TIM15 $38 + constant TIM15_CCR2
TIM15 $44 + constant TIM15_BDTR
TIM15 $54 + constant TIM15_DTR2
TIM15 $5C + constant TIM15_TISEL
TIM15 $60 + constant TIM15_AF1
TIM15 $64 + constant TIM15_AF2
TIM15 $3DC + constant TIM15_DCR
TIM15 $3E0 + constant TIM15_DMAR

\ TIM16 starts at $40014400
$40014400 constant TIM16
TIM16 $0 + constant TIM16_CR1
TIM16 $4 + constant TIM16_CR2
TIM16 $C + constant TIM16_DIER
TIM16 $10 + constant TIM16_SR
TIM16 $14 + constant TIM16_EGR
TIM16 $18 + constant TIM16_CCMR1_Output
TIM16 $18 + constant TIM16_CCMR1_Input
TIM16 $20 + constant TIM16_CCER
TIM16 $24 + constant TIM16_CNT
TIM16 $28 + constant TIM16_PSC
TIM16 $2C + constant TIM16_ARR
TIM16 $30 + constant TIM16_RCR
TIM16 $34 + constant TIM16_CCR1
TIM16 $44 + constant TIM16_BDTR
TIM16 $54 + constant TIM16_DTR2
TIM16 $5C + constant TIM16_TISEL
TIM16 $60 + constant TIM16_AF1
TIM16 $64 + constant TIM16_AF2
TIM16 $68 + constant TIM16_OR1
TIM16 $3DC + constant TIM16_DCR
TIM16 $3E0 + constant TIM16_DMAR

\ TIM17 starts at $40014800
$40014800 constant TIM17
TIM17 $0 + constant TIM17_CR1
TIM17 $4 + constant TIM17_CR2
TIM17 $C + constant TIM17_DIER
TIM17 $10 + constant TIM17_SR
TIM17 $14 + constant TIM17_EGR
TIM17 $18 + constant TIM17_CCMR1_Output
TIM17 $18 + constant TIM17_CCMR1_Input
TIM17 $20 + constant TIM17_CCER
TIM17 $24 + constant TIM17_CNT
TIM17 $28 + constant TIM17_PSC
TIM17 $2C + constant TIM17_ARR
TIM17 $30 + constant TIM17_RCR
TIM17 $34 + constant TIM17_CCR1
TIM17 $44 + constant TIM17_BDTR
TIM17 $54 + constant TIM17_DTR2
TIM17 $5C + constant TIM17_TISEL
TIM17 $60 + constant TIM17_AF1
TIM17 $64 + constant TIM17_AF2
TIM17 $68 + constant TIM17_OR1
TIM17 $3DC + constant TIM17_DCR
TIM17 $3E0 + constant TIM17_DMAR

\ TIM2 starts at $40000000
$40000000 constant TIM2
TIM2 $0 + constant TIM2_CR1
TIM2 $4 + constant TIM2_CR2
TIM2 $8 + constant TIM2_SMCR
TIM2 $C + constant TIM2_DIER
TIM2 $10 + constant TIM2_SR
TIM2 $14 + constant TIM2_EGR
TIM2 $18 + constant TIM2_CCMR1_Output
TIM2 $18 + constant TIM2_CCMR1_Input
TIM2 $1C + constant TIM2_CCMR2_Output
TIM2 $1C + constant TIM2_CCMR2_Input
TIM2 $20 + constant TIM2_CCER
TIM2 $24 + constant TIM2_CNT
TIM2 $28 + constant TIM2_PSC
TIM2 $2C + constant TIM2_ARR
TIM2 $30 + constant TIM2_RCR
TIM2 $34 + constant TIM2_CCR1
TIM2 $38 + constant TIM2_CCR2
TIM2 $3C + constant TIM2_CCR3
TIM2 $40 + constant TIM2_CCR4
TIM2 $44 + constant TIM2_BDTR
TIM2 $48 + constant TIM2_CCR5
TIM2 $4C + constant TIM2_CCR6
TIM2 $50 + constant TIM2_CCMR3_Output
TIM2 $54 + constant TIM2_DTR2
TIM2 $58 + constant TIM2_ECR
TIM2 $5C + constant TIM2_TISEL
TIM2 $60 + constant TIM2_AF1
TIM2 $64 + constant TIM2_AF2
TIM2 $3DC + constant TIM2_DCR
TIM2 $3E0 + constant TIM2_DMAR

\ TIM3 starts at $40000400
$40000400 constant TIM3
TIM3 $0 + constant TIM3_CR1
TIM3 $4 + constant TIM3_CR2
TIM3 $8 + constant TIM3_SMCR
TIM3 $C + constant TIM3_DIER
TIM3 $10 + constant TIM3_SR
TIM3 $14 + constant TIM3_EGR
TIM3 $18 + constant TIM3_CCMR1_Output
TIM3 $18 + constant TIM3_CCMR1_Input
TIM3 $1C + constant TIM3_CCMR2_Output
TIM3 $1C + constant TIM3_CCMR2_Input
TIM3 $20 + constant TIM3_CCER
TIM3 $24 + constant TIM3_CNT
TIM3 $28 + constant TIM3_PSC
TIM3 $2C + constant TIM3_ARR
TIM3 $30 + constant TIM3_RCR
TIM3 $34 + constant TIM3_CCR1
TIM3 $38 + constant TIM3_CCR2
TIM3 $3C + constant TIM3_CCR3
TIM3 $40 + constant TIM3_CCR4
TIM3 $44 + constant TIM3_BDTR
TIM3 $48 + constant TIM3_CCR5
TIM3 $4C + constant TIM3_CCR6
TIM3 $50 + constant TIM3_CCMR3_Output
TIM3 $54 + constant TIM3_DTR2
TIM3 $58 + constant TIM3_ECR
TIM3 $5C + constant TIM3_TISEL
TIM3 $60 + constant TIM3_AF1
TIM3 $64 + constant TIM3_AF2
TIM3 $3DC + constant TIM3_DCR
TIM3 $3E0 + constant TIM3_DMAR

\ TIM4 starts at $40000800
$40000800 constant TIM4
TIM4 $0 + constant TIM4_CR1
TIM4 $4 + constant TIM4_CR2
TIM4 $8 + constant TIM4_SMCR
TIM4 $C + constant TIM4_DIER
TIM4 $10 + constant TIM4_SR
TIM4 $14 + constant TIM4_EGR
TIM4 $18 + constant TIM4_CCMR1_Output
TIM4 $18 + constant TIM4_CCMR1_Input
TIM4 $1C + constant TIM4_CCMR2_Output
TIM4 $1C + constant TIM4_CCMR2_Input
TIM4 $20 + constant TIM4_CCER
TIM4 $24 + constant TIM4_CNT
TIM4 $28 + constant TIM4_PSC
TIM4 $2C + constant TIM4_ARR
TIM4 $30 + constant TIM4_RCR
TIM4 $34 + constant TIM4_CCR1
TIM4 $38 + constant TIM4_CCR2
TIM4 $3C + constant TIM4_CCR3
TIM4 $40 + constant TIM4_CCR4
TIM4 $44 + constant TIM4_BDTR
TIM4 $48 + constant TIM4_CCR5
TIM4 $4C + constant TIM4_CCR6
TIM4 $50 + constant TIM4_CCMR3_Output
TIM4 $54 + constant TIM4_DTR2
TIM4 $58 + constant TIM4_ECR
TIM4 $5C + constant TIM4_TISEL
TIM4 $60 + constant TIM4_AF1
TIM4 $64 + constant TIM4_AF2
TIM4 $3DC + constant TIM4_DCR
TIM4 $3E0 + constant TIM4_DMAR

\ TIM6 starts at $40001000
$40001000 constant TIM6
TIM6 $0 + constant TIM6_CR1
TIM6 $4 + constant TIM6_CR2
TIM6 $C + constant TIM6_DIER
TIM6 $10 + constant TIM6_SR
TIM6 $14 + constant TIM6_EGR
TIM6 $24 + constant TIM6_CNT
TIM6 $28 + constant TIM6_PSC
TIM6 $2C + constant TIM6_ARR

\ TIM7 starts at $40001400
$40001400 constant TIM7
TIM7 $0 + constant TIM7_CR1
TIM7 $4 + constant TIM7_CR2
TIM7 $C + constant TIM7_DIER
TIM7 $10 + constant TIM7_SR
TIM7 $14 + constant TIM7_EGR
TIM7 $24 + constant TIM7_CNT
TIM7 $28 + constant TIM7_PSC
TIM7 $2C + constant TIM7_ARR

\ TIM8 starts at $40013400
$40013400 constant TIM8
TIM8 $0 + constant TIM8_CR1
TIM8 $4 + constant TIM8_CR2
TIM8 $8 + constant TIM8_SMCR
TIM8 $C + constant TIM8_DIER
TIM8 $10 + constant TIM8_SR
TIM8 $14 + constant TIM8_EGR
TIM8 $18 + constant TIM8_CCMR1_Output
TIM8 $18 + constant TIM8_CCMR1_Input
TIM8 $1C + constant TIM8_CCMR2_Output
TIM8 $1C + constant TIM8_CCMR2_Input
TIM8 $20 + constant TIM8_CCER
TIM8 $24 + constant TIM8_CNT
TIM8 $28 + constant TIM8_PSC
TIM8 $2C + constant TIM8_ARR
TIM8 $30 + constant TIM8_RCR
TIM8 $34 + constant TIM8_CCR1
TIM8 $38 + constant TIM8_CCR2
TIM8 $3C + constant TIM8_CCR3
TIM8 $40 + constant TIM8_CCR4
TIM8 $44 + constant TIM8_BDTR
TIM8 $48 + constant TIM8_CCR5
TIM8 $4C + constant TIM8_CCR6
TIM8 $50 + constant TIM8_CCMR3_Output
TIM8 $54 + constant TIM8_DTR2
TIM8 $58 + constant TIM8_ECR
TIM8 $5C + constant TIM8_TISEL
TIM8 $60 + constant TIM8_AF1
TIM8 $64 + constant TIM8_AF2
TIM8 $3DC + constant TIM8_DCR
TIM8 $3E0 + constant TIM8_DMAR

\ UART4 starts at $40004C00
$40004C00 constant UART4
UART4 $0 + constant UART4_CR1
UART4 $4 + constant UART4_CR2
UART4 $8 + constant UART4_CR3
UART4 $C + constant UART4_BRR
UART4 $10 + constant UART4_GTPR
UART4 $14 + constant UART4_RTOR
UART4 $18 + constant UART4_RQR
UART4 $1C + constant UART4_ISR
UART4 $20 + constant UART4_ICR
UART4 $24 + constant UART4_RDR
UART4 $28 + constant UART4_TDR
UART4 $2C + constant UART4_PRESC

\ UCPD1 starts at $4000A000
$4000A000 constant UCPD1
UCPD1 $0 + constant UCPD1_CFG1
UCPD1 $4 + constant UCPD1_CFG2
UCPD1 $C + constant UCPD1_CR
UCPD1 $10 + constant UCPD1_IMR
UCPD1 $14 + constant UCPD1_SR
UCPD1 $18 + constant UCPD1_ICR
UCPD1 $1C + constant UCPD1_TX_ORDSET
UCPD1 $20 + constant UCPD1_TX_PAYSZ
UCPD1 $24 + constant UCPD1_TXDR
UCPD1 $28 + constant UCPD1_RX_ORDSET
UCPD1 $2C + constant UCPD1_RX_PAYSZ
UCPD1 $30 + constant UCPD1_RXDR
UCPD1 $34 + constant UCPD1_RX_ORDEXT1
UCPD1 $38 + constant UCPD1_RX_ORDEXT2

\ USART1 starts at $40013800
$40013800 constant USART1
USART1 $0 + constant USART1_CR1
USART1 $4 + constant USART1_CR2
USART1 $8 + constant USART1_CR3
USART1 $C + constant USART1_BRR
USART1 $10 + constant USART1_GTPR
USART1 $14 + constant USART1_RTOR
USART1 $18 + constant USART1_RQR
USART1 $1C + constant USART1_ISR
USART1 $20 + constant USART1_ICR
USART1 $24 + constant USART1_RDR
USART1 $28 + constant USART1_TDR
USART1 $2C + constant USART1_PRESC

\ USART2 starts at $40004400
$40004400 constant USART2
USART2 $0 + constant USART2_CR1
USART2 $4 + constant USART2_CR2
USART2 $8 + constant USART2_CR3
USART2 $C + constant USART2_BRR
USART2 $10 + constant USART2_GTPR
USART2 $14 + constant USART2_RTOR
USART2 $18 + constant USART2_RQR
USART2 $1C + constant USART2_ISR
USART2 $20 + constant USART2_ICR
USART2 $24 + constant USART2_RDR
USART2 $28 + constant USART2_TDR
USART2 $2C + constant USART2_PRESC

\ USART3 starts at $40004800
$40004800 constant USART3
USART3 $0 + constant USART3_CR1
USART3 $4 + constant USART3_CR2
USART3 $8 + constant USART3_CR3
USART3 $C + constant USART3_BRR
USART3 $10 + constant USART3_GTPR
USART3 $14 + constant USART3_RTOR
USART3 $18 + constant USART3_RQR
USART3 $1C + constant USART3_ISR
USART3 $20 + constant USART3_ICR
USART3 $24 + constant USART3_RDR
USART3 $28 + constant USART3_TDR
USART3 $2C + constant USART3_PRESC

\ USB starts at $40005C00
$40005C00 constant USB
USB $0 + constant USB_EP0R
USB $4 + constant USB_EP1R
USB $8 + constant USB_EP2R
USB $C + constant USB_EP3R
USB $10 + constant USB_EP4R
USB $14 + constant USB_EP5R
USB $18 + constant USB_EP6R
USB $1C + constant USB_EP7R
USB $40 + constant USB_CNTR
USB $44 + constant USB_ISTR
USB $48 + constant USB_FNR
USB $4C + constant USB_DADDR
USB $50 + constant USB_BTABLE

\ VREFBUF starts at $40010030
$40010030 constant VREFBUF
VREFBUF $0 + constant VREFBUF_CSR
VREFBUF $4 + constant VREFBUF_CCR

\ WWDG starts at $40002C00
$40002C00 constant WWDG
WWDG $0 + constant WWDG_CR
WWDG $4 + constant WWDG_CFR
WWDG $8 + constant WWDG_SR

