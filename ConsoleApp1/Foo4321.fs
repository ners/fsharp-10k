namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4321 = Foo of Foo4320 | Bar

[<RequireQualifiedAccess>]
module Foo4321 =
    let foo: Foo4321 = Foo4321.Foo Foo4320.foo
