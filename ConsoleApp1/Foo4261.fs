namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4261 = Foo of Foo4260 | Bar

[<RequireQualifiedAccess>]
module Foo4261 =
    let foo: Foo4261 = Foo4261.Foo Foo4260.foo
