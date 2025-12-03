namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3356 = Foo of Foo3355 | Bar

[<RequireQualifiedAccess>]
module Foo3356 =
    let foo: Foo3356 = Foo3356.Foo Foo3355.foo
