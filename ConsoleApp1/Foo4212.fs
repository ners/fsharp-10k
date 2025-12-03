namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4212 = Foo of Foo4211 | Bar

[<RequireQualifiedAccess>]
module Foo4212 =
    let foo: Foo4212 = Foo4212.Foo Foo4211.foo
