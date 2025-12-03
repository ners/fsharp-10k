namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3751 = Foo of Foo3750 | Bar

[<RequireQualifiedAccess>]
module Foo3751 =
    let foo: Foo3751 = Foo3751.Foo Foo3750.foo
