namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4070 = Foo of Foo4069 | Bar

[<RequireQualifiedAccess>]
module Foo4070 =
    let foo: Foo4070 = Foo4070.Foo Foo4069.foo
