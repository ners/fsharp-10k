namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5802 = Foo of Foo5801 | Bar

[<RequireQualifiedAccess>]
module Foo5802 =
    let foo: Foo5802 = Foo5802.Foo Foo5801.foo
