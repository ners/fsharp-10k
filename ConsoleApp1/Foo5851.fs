namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5851 = Foo of Foo5850 | Bar

[<RequireQualifiedAccess>]
module Foo5851 =
    let foo: Foo5851 = Foo5851.Foo Foo5850.foo
