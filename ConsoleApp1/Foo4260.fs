namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4260 = Foo of Foo4259 | Bar

[<RequireQualifiedAccess>]
module Foo4260 =
    let foo: Foo4260 = Foo4260.Foo Foo4259.foo
