namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3976 = Foo of Foo3975 | Bar

[<RequireQualifiedAccess>]
module Foo3976 =
    let foo: Foo3976 = Foo3976.Foo Foo3975.foo
