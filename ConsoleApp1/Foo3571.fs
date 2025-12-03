namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3571 = Foo of Foo3570 | Bar

[<RequireQualifiedAccess>]
module Foo3571 =
    let foo: Foo3571 = Foo3571.Foo Foo3570.foo
