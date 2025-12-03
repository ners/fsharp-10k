namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3960 = Foo of Foo3959 | Bar

[<RequireQualifiedAccess>]
module Foo3960 =
    let foo: Foo3960 = Foo3960.Foo Foo3959.foo
