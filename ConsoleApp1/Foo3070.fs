namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3070 = Foo of Foo3069 | Bar

[<RequireQualifiedAccess>]
module Foo3070 =
    let foo: Foo3070 = Foo3070.Foo Foo3069.foo
