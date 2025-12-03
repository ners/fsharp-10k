namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo643 = Foo of Foo642 | Bar

[<RequireQualifiedAccess>]
module Foo643 =
    let foo: Foo643 = Foo643.Foo Foo642.foo
