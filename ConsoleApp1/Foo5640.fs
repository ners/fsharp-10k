namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5640 = Foo of Foo5639 | Bar

[<RequireQualifiedAccess>]
module Foo5640 =
    let foo: Foo5640 = Foo5640.Foo Foo5639.foo
