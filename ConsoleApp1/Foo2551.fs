namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2551 = Foo of Foo2550 | Bar

[<RequireQualifiedAccess>]
module Foo2551 =
    let foo: Foo2551 = Foo2551.Foo Foo2550.foo
