namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4275 = Foo of Foo4274 | Bar

[<RequireQualifiedAccess>]
module Foo4275 =
    let foo: Foo4275 = Foo4275.Foo Foo4274.foo
