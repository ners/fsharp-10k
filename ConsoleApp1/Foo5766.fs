namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5766 = Foo of Foo5765 | Bar

[<RequireQualifiedAccess>]
module Foo5766 =
    let foo: Foo5766 = Foo5766.Foo Foo5765.foo
