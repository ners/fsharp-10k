namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9590 = Foo of Foo9589 | Bar

[<RequireQualifiedAccess>]
module Foo9590 =
    let foo: Foo9590 = Foo9590.Foo Foo9589.foo
