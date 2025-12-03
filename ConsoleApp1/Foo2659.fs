namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2659 = Foo of Foo2658 | Bar

[<RequireQualifiedAccess>]
module Foo2659 =
    let foo: Foo2659 = Foo2659.Foo Foo2658.foo
