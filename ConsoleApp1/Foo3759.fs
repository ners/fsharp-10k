namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3759 = Foo of Foo3758 | Bar

[<RequireQualifiedAccess>]
module Foo3759 =
    let foo: Foo3759 = Foo3759.Foo Foo3758.foo
