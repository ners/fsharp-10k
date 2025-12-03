namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4136 = Foo of Foo4135 | Bar

[<RequireQualifiedAccess>]
module Foo4136 =
    let foo: Foo4136 = Foo4136.Foo Foo4135.foo
