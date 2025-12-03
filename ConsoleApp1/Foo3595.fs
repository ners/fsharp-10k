namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3595 = Foo of Foo3594 | Bar

[<RequireQualifiedAccess>]
module Foo3595 =
    let foo: Foo3595 = Foo3595.Foo Foo3594.foo
