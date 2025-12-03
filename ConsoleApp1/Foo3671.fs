namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3671 = Foo of Foo3670 | Bar

[<RequireQualifiedAccess>]
module Foo3671 =
    let foo: Foo3671 = Foo3671.Foo Foo3670.foo
