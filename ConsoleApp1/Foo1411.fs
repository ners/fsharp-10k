namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1411 = Foo of Foo1410 | Bar

[<RequireQualifiedAccess>]
module Foo1411 =
    let foo: Foo1411 = Foo1411.Foo Foo1410.foo
