namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3150 = Foo of Foo3149 | Bar

[<RequireQualifiedAccess>]
module Foo3150 =
    let foo: Foo3150 = Foo3150.Foo Foo3149.foo
