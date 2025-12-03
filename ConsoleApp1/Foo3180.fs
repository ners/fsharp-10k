namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3180 = Foo of Foo3179 | Bar

[<RequireQualifiedAccess>]
module Foo3180 =
    let foo: Foo3180 = Foo3180.Foo Foo3179.foo
