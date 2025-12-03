namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3793 = Foo of Foo3792 | Bar

[<RequireQualifiedAccess>]
module Foo3793 =
    let foo: Foo3793 = Foo3793.Foo Foo3792.foo
