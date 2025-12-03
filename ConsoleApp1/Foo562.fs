namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo562 = Foo of Foo561 | Bar

[<RequireQualifiedAccess>]
module Foo562 =
    let foo: Foo562 = Foo562.Foo Foo561.foo
