namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo572 = Foo of Foo571 | Bar

[<RequireQualifiedAccess>]
module Foo572 =
    let foo: Foo572 = Foo572.Foo Foo571.foo
