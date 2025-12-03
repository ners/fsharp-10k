namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1988 = Foo of Foo1987 | Bar

[<RequireQualifiedAccess>]
module Foo1988 =
    let foo: Foo1988 = Foo1988.Foo Foo1987.foo
