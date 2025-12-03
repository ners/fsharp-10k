namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5551 = Foo of Foo5550 | Bar

[<RequireQualifiedAccess>]
module Foo5551 =
    let foo: Foo5551 = Foo5551.Foo Foo5550.foo
