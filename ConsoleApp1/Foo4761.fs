namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4761 = Foo of Foo4760 | Bar

[<RequireQualifiedAccess>]
module Foo4761 =
    let foo: Foo4761 = Foo4761.Foo Foo4760.foo
