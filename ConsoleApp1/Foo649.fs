namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo649 = Foo of Foo648 | Bar

[<RequireQualifiedAccess>]
module Foo649 =
    let foo: Foo649 = Foo649.Foo Foo648.foo
