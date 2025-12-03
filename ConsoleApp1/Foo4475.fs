namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4475 = Foo of Foo4474 | Bar

[<RequireQualifiedAccess>]
module Foo4475 =
    let foo: Foo4475 = Foo4475.Foo Foo4474.foo
