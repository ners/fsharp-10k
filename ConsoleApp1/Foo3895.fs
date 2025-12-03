namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3895 = Foo of Foo3894 | Bar

[<RequireQualifiedAccess>]
module Foo3895 =
    let foo: Foo3895 = Foo3895.Foo Foo3894.foo
