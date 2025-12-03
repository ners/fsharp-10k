namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4416 = Foo of Foo4415 | Bar

[<RequireQualifiedAccess>]
module Foo4416 =
    let foo: Foo4416 = Foo4416.Foo Foo4415.foo
