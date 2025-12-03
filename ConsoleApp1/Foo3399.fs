namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3399 = Foo of Foo3398 | Bar

[<RequireQualifiedAccess>]
module Foo3399 =
    let foo: Foo3399 = Foo3399.Foo Foo3398.foo
