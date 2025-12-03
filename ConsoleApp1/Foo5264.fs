namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5264 = Foo of Foo5263 | Bar

[<RequireQualifiedAccess>]
module Foo5264 =
    let foo: Foo5264 = Foo5264.Foo Foo5263.foo
