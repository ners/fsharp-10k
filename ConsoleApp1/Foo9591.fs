namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9591 = Foo of Foo9590 | Bar

[<RequireQualifiedAccess>]
module Foo9591 =
    let foo: Foo9591 = Foo9591.Foo Foo9590.foo
