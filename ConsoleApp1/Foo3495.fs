namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3495 = Foo of Foo3494 | Bar

[<RequireQualifiedAccess>]
module Foo3495 =
    let foo: Foo3495 = Foo3495.Foo Foo3494.foo
