namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4483 = Foo of Foo4482 | Bar

[<RequireQualifiedAccess>]
module Foo4483 =
    let foo: Foo4483 = Foo4483.Foo Foo4482.foo
