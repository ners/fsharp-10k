namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4454 = Foo of Foo4453 | Bar

[<RequireQualifiedAccess>]
module Foo4454 =
    let foo: Foo4454 = Foo4454.Foo Foo4453.foo
