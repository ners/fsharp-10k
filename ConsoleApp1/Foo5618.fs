namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5618 = Foo of Foo5617 | Bar

[<RequireQualifiedAccess>]
module Foo5618 =
    let foo: Foo5618 = Foo5618.Foo Foo5617.foo
