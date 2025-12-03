namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3712 = Foo of Foo3711 | Bar

[<RequireQualifiedAccess>]
module Foo3712 =
    let foo: Foo3712 = Foo3712.Foo Foo3711.foo
