namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5784 = Foo of Foo5783 | Bar

[<RequireQualifiedAccess>]
module Foo5784 =
    let foo: Foo5784 = Foo5784.Foo Foo5783.foo
