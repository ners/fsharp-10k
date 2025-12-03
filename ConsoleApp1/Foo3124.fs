namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3124 = Foo of Foo3123 | Bar

[<RequireQualifiedAccess>]
module Foo3124 =
    let foo: Foo3124 = Foo3124.Foo Foo3123.foo
