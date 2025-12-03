namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3977 = Foo of Foo3976 | Bar

[<RequireQualifiedAccess>]
module Foo3977 =
    let foo: Foo3977 = Foo3977.Foo Foo3976.foo
