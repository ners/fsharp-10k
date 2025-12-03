namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3294 = Foo of Foo3293 | Bar

[<RequireQualifiedAccess>]
module Foo3294 =
    let foo: Foo3294 = Foo3294.Foo Foo3293.foo
