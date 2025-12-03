namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1565 = Foo of Foo1564 | Bar

[<RequireQualifiedAccess>]
module Foo1565 =
    let foo: Foo1565 = Foo1565.Foo Foo1564.foo
