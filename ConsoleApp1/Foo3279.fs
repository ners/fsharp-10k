namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3279 = Foo of Foo3278 | Bar

[<RequireQualifiedAccess>]
module Foo3279 =
    let foo: Foo3279 = Foo3279.Foo Foo3278.foo
