namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3446 = Foo of Foo3445 | Bar

[<RequireQualifiedAccess>]
module Foo3446 =
    let foo: Foo3446 = Foo3446.Foo Foo3445.foo
