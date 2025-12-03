namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3825 = Foo of Foo3824 | Bar

[<RequireQualifiedAccess>]
module Foo3825 =
    let foo: Foo3825 = Foo3825.Foo Foo3824.foo
