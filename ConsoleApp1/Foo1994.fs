namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1994 = Foo of Foo1993 | Bar

[<RequireQualifiedAccess>]
module Foo1994 =
    let foo: Foo1994 = Foo1994.Foo Foo1993.foo
