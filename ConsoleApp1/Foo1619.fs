namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1619 = Foo of Foo1618 | Bar

[<RequireQualifiedAccess>]
module Foo1619 =
    let foo: Foo1619 = Foo1619.Foo Foo1618.foo
