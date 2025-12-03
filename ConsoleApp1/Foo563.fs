namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo563 = Foo of Foo562 | Bar

[<RequireQualifiedAccess>]
module Foo563 =
    let foo: Foo563 = Foo563.Foo Foo562.foo
