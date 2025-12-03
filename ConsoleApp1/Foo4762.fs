namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4762 = Foo of Foo4761 | Bar

[<RequireQualifiedAccess>]
module Foo4762 =
    let foo: Foo4762 = Foo4762.Foo Foo4761.foo
