namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3699 = Foo of Foo3698 | Bar

[<RequireQualifiedAccess>]
module Foo3699 =
    let foo: Foo3699 = Foo3699.Foo Foo3698.foo
