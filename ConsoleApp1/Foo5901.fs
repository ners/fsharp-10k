namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5901 = Foo of Foo5900 | Bar

[<RequireQualifiedAccess>]
module Foo5901 =
    let foo: Foo5901 = Foo5901.Foo Foo5900.foo
