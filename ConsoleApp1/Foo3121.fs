namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3121 = Foo of Foo3120 | Bar

[<RequireQualifiedAccess>]
module Foo3121 =
    let foo: Foo3121 = Foo3121.Foo Foo3120.foo
