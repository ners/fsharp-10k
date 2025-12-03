namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1985 = Foo of Foo1984 | Bar

[<RequireQualifiedAccess>]
module Foo1985 =
    let foo: Foo1985 = Foo1985.Foo Foo1984.foo
