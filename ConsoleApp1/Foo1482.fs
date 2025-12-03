namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1482 = Foo of Foo1481 | Bar

[<RequireQualifiedAccess>]
module Foo1482 =
    let foo: Foo1482 = Foo1482.Foo Foo1481.foo
