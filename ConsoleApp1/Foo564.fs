namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo564 = Foo of Foo563 | Bar

[<RequireQualifiedAccess>]
module Foo564 =
    let foo: Foo564 = Foo564.Foo Foo563.foo
