namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1293 = Foo of Foo1292 | Bar

[<RequireQualifiedAccess>]
module Foo1293 =
    let foo: Foo1293 = Foo1293.Foo Foo1292.foo
