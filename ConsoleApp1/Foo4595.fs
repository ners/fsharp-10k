namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4595 = Foo of Foo4594 | Bar

[<RequireQualifiedAccess>]
module Foo4595 =
    let foo: Foo4595 = Foo4595.Foo Foo4594.foo
