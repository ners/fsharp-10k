namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4476 = Foo of Foo4475 | Bar

[<RequireQualifiedAccess>]
module Foo4476 =
    let foo: Foo4476 = Foo4476.Foo Foo4475.foo
