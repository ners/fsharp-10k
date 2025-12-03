namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3747 = Foo of Foo3746 | Bar

[<RequireQualifiedAccess>]
module Foo3747 =
    let foo: Foo3747 = Foo3747.Foo Foo3746.foo
