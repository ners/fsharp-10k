namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2728 = Foo of Foo2727 | Bar

[<RequireQualifiedAccess>]
module Foo2728 =
    let foo: Foo2728 = Foo2728.Foo Foo2727.foo
