namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3391 = Foo of Foo3390 | Bar

[<RequireQualifiedAccess>]
module Foo3391 =
    let foo: Foo3391 = Foo3391.Foo Foo3390.foo
