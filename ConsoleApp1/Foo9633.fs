namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9633 = Foo of Foo9632 | Bar

[<RequireQualifiedAccess>]
module Foo9633 =
    let foo: Foo9633 = Foo9633.Foo Foo9632.foo
