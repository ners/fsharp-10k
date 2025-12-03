namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3089 = Foo of Foo3088 | Bar

[<RequireQualifiedAccess>]
module Foo3089 =
    let foo: Foo3089 = Foo3089.Foo Foo3088.foo
