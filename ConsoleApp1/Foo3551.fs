namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3551 = Foo of Foo3550 | Bar

[<RequireQualifiedAccess>]
module Foo3551 =
    let foo: Foo3551 = Foo3551.Foo Foo3550.foo
