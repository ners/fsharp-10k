namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4625 = Foo of Foo4624 | Bar

[<RequireQualifiedAccess>]
module Foo4625 =
    let foo: Foo4625 = Foo4625.Foo Foo4624.foo
