namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3351 = Foo of Foo3350 | Bar

[<RequireQualifiedAccess>]
module Foo3351 =
    let foo: Foo3351 = Foo3351.Foo Foo3350.foo
