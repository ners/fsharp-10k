namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4135 = Foo of Foo4134 | Bar

[<RequireQualifiedAccess>]
module Foo4135 =
    let foo: Foo4135 = Foo4135.Foo Foo4134.foo
