namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3734 = Foo of Foo3733 | Bar

[<RequireQualifiedAccess>]
module Foo3734 =
    let foo: Foo3734 = Foo3734.Foo Foo3733.foo
