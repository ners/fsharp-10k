namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3425 = Foo of Foo3424 | Bar

[<RequireQualifiedAccess>]
module Foo3425 =
    let foo: Foo3425 = Foo3425.Foo Foo3424.foo
