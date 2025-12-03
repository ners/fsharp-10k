namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5605 = Foo of Foo5604 | Bar

[<RequireQualifiedAccess>]
module Foo5605 =
    let foo: Foo5605 = Foo5605.Foo Foo5604.foo
