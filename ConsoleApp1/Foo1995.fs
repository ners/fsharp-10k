namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1995 = Foo of Foo1994 | Bar

[<RequireQualifiedAccess>]
module Foo1995 =
    let foo: Foo1995 = Foo1995.Foo Foo1994.foo
