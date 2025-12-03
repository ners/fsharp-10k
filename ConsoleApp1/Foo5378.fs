namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5378 = Foo of Foo5377 | Bar

[<RequireQualifiedAccess>]
module Foo5378 =
    let foo: Foo5378 = Foo5378.Foo Foo5377.foo
