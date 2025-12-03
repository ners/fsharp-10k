namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo528 = Foo of Foo527 | Bar

[<RequireQualifiedAccess>]
module Foo528 =
    let foo: Foo528 = Foo528.Foo Foo527.foo
