namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4626 = Foo of Foo4625 | Bar

[<RequireQualifiedAccess>]
module Foo4626 =
    let foo: Foo4626 = Foo4626.Foo Foo4625.foo
