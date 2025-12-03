namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1986 = Foo of Foo1985 | Bar

[<RequireQualifiedAccess>]
module Foo1986 =
    let foo: Foo1986 = Foo1986.Foo Foo1985.foo
