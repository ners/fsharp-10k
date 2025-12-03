namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3213 = Foo of Foo3212 | Bar

[<RequireQualifiedAccess>]
module Foo3213 =
    let foo: Foo3213 = Foo3213.Foo Foo3212.foo
