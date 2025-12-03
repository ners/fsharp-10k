namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4470 = Foo of Foo4469 | Bar

[<RequireQualifiedAccess>]
module Foo4470 =
    let foo: Foo4470 = Foo4470.Foo Foo4469.foo
