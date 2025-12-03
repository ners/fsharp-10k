namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1618 = Foo of Foo1617 | Bar

[<RequireQualifiedAccess>]
module Foo1618 =
    let foo: Foo1618 = Foo1618.Foo Foo1617.foo
