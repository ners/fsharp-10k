namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9489 = Foo of Foo9488 | Bar

[<RequireQualifiedAccess>]
module Foo9489 =
    let foo: Foo9489 = Foo9489.Foo Foo9488.foo
