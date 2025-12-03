namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1294 = Foo of Foo1293 | Bar

[<RequireQualifiedAccess>]
module Foo1294 =
    let foo: Foo1294 = Foo1294.Foo Foo1293.foo
