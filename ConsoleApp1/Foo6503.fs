namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6503 = Foo of Foo6502 | Bar

[<RequireQualifiedAccess>]
module Foo6503 =
    let foo: Foo6503 = Foo6503.Foo Foo6502.foo
