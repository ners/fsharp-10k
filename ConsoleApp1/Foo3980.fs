namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3980 = Foo of Foo3979 | Bar

[<RequireQualifiedAccess>]
module Foo3980 =
    let foo: Foo3980 = Foo3980.Foo Foo3979.foo
