namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5333 = Foo of Foo5332 | Bar

[<RequireQualifiedAccess>]
module Foo5333 =
    let foo: Foo5333 = Foo5333.Foo Foo5332.foo
