namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4343 = Foo of Foo4342 | Bar

[<RequireQualifiedAccess>]
module Foo4343 =
    let foo: Foo4343 = Foo4343.Foo Foo4342.foo
