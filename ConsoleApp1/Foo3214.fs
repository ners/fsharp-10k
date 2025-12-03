namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3214 = Foo of Foo3213 | Bar

[<RequireQualifiedAccess>]
module Foo3214 =
    let foo: Foo3214 = Foo3214.Foo Foo3213.foo
