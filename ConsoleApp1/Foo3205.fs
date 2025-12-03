namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3205 = Foo of Foo3204 | Bar

[<RequireQualifiedAccess>]
module Foo3205 =
    let foo: Foo3205 = Foo3205.Foo Foo3204.foo
