namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1355 = Foo of Foo1354 | Bar

[<RequireQualifiedAccess>]
module Foo1355 =
    let foo: Foo1355 = Foo1355.Foo Foo1354.foo
