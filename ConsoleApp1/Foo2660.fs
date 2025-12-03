namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2660 = Foo of Foo2659 | Bar

[<RequireQualifiedAccess>]
module Foo2660 =
    let foo: Foo2660 = Foo2660.Foo Foo2659.foo
