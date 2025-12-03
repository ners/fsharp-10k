namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3515 = Foo of Foo3514 | Bar

[<RequireQualifiedAccess>]
module Foo3515 =
    let foo: Foo3515 = Foo3515.Foo Foo3514.foo
