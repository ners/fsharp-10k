namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1492 = Foo of Foo1491 | Bar

[<RequireQualifiedAccess>]
module Foo1492 =
    let foo: Foo1492 = Foo1492.Foo Foo1491.foo
