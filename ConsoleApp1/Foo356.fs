namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo356 = Foo of Foo355 | Bar

[<RequireQualifiedAccess>]
module Foo356 =
    let foo: Foo356 = Foo356.Foo Foo355.foo
