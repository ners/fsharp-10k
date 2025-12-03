namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5795 = Foo of Foo5794 | Bar

[<RequireQualifiedAccess>]
module Foo5795 =
    let foo: Foo5795 = Foo5795.Foo Foo5794.foo
