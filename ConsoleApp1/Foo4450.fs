namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4450 = Foo of Foo4449 | Bar

[<RequireQualifiedAccess>]
module Foo4450 =
    let foo: Foo4450 = Foo4450.Foo Foo4449.foo
