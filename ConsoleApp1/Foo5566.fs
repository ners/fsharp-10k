namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5566 = Foo of Foo5565 | Bar

[<RequireQualifiedAccess>]
module Foo5566 =
    let foo: Foo5566 = Foo5566.Foo Foo5565.foo
