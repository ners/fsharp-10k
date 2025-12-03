namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3760 = Foo of Foo3759 | Bar

[<RequireQualifiedAccess>]
module Foo3760 =
    let foo: Foo3760 = Foo3760.Foo Foo3759.foo
