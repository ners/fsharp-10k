namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4380 = Foo of Foo4379 | Bar

[<RequireQualifiedAccess>]
module Foo4380 =
    let foo: Foo4380 = Foo4380.Foo Foo4379.foo
