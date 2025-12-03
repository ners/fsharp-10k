namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1566 = Foo of Foo1565 | Bar

[<RequireQualifiedAccess>]
module Foo1566 =
    let foo: Foo1566 = Foo1566.Foo Foo1565.foo
