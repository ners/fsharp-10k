namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5765 = Foo of Foo5764 | Bar

[<RequireQualifiedAccess>]
module Foo5765 =
    let foo: Foo5765 = Foo5765.Foo Foo5764.foo
