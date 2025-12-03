namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4071 = Foo of Foo4070 | Bar

[<RequireQualifiedAccess>]
module Foo4071 =
    let foo: Foo4071 = Foo4071.Foo Foo4070.foo
