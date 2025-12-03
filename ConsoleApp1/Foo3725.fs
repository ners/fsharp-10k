namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3725 = Foo of Foo3724 | Bar

[<RequireQualifiedAccess>]
module Foo3725 =
    let foo: Foo3725 = Foo3725.Foo Foo3724.foo
