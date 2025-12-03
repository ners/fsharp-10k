namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5796 = Foo of Foo5795 | Bar

[<RequireQualifiedAccess>]
module Foo5796 =
    let foo: Foo5796 = Foo5796.Foo Foo5795.foo
