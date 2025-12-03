namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3494 = Foo of Foo3493 | Bar

[<RequireQualifiedAccess>]
module Foo3494 =
    let foo: Foo3494 = Foo3494.Foo Foo3493.foo
