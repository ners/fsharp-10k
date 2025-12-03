namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3826 = Foo of Foo3825 | Bar

[<RequireQualifiedAccess>]
module Foo3826 =
    let foo: Foo3826 = Foo3826.Foo Foo3825.foo
