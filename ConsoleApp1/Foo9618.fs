namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9618 = Foo of Foo9617 | Bar

[<RequireQualifiedAccess>]
module Foo9618 =
    let foo: Foo9618 = Foo9618.Foo Foo9617.foo
