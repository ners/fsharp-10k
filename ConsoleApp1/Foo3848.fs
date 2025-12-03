namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3848 = Foo of Foo3847 | Bar

[<RequireQualifiedAccess>]
module Foo3848 =
    let foo: Foo3848 = Foo3848.Foo Foo3847.foo
