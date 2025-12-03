namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3007 = Foo of Foo3006 | Bar

[<RequireQualifiedAccess>]
module Foo3007 =
    let foo: Foo3007 = Foo3007.Foo Foo3006.foo
