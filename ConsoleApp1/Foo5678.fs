namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5678 = Foo of Foo5677 | Bar

[<RequireQualifiedAccess>]
module Foo5678 =
    let foo: Foo5678 = Foo5678.Foo Foo5677.foo
