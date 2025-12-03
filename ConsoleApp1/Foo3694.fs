namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3694 = Foo of Foo3693 | Bar

[<RequireQualifiedAccess>]
module Foo3694 =
    let foo: Foo3694 = Foo3694.Foo Foo3693.foo
