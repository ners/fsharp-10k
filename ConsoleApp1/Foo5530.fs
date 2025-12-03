namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5530 = Foo of Foo5529 | Bar

[<RequireQualifiedAccess>]
module Foo5530 =
    let foo: Foo5530 = Foo5530.Foo Foo5529.foo
