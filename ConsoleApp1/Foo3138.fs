namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3138 = Foo of Foo3137 | Bar

[<RequireQualifiedAccess>]
module Foo3138 =
    let foo: Foo3138 = Foo3138.Foo Foo3137.foo
