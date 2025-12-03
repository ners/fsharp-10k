namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5626 = Foo of Foo5625 | Bar

[<RequireQualifiedAccess>]
module Foo5626 =
    let foo: Foo5626 = Foo5626.Foo Foo5625.foo
