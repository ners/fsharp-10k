namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3503 = Foo of Foo3502 | Bar

[<RequireQualifiedAccess>]
module Foo3503 =
    let foo: Foo3503 = Foo3503.Foo Foo3502.foo
