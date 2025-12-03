namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3040 = Foo of Foo3039 | Bar

[<RequireQualifiedAccess>]
module Foo3040 =
    let foo: Foo3040 = Foo3040.Foo Foo3039.foo
