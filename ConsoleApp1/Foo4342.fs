namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4342 = Foo of Foo4341 | Bar

[<RequireQualifiedAccess>]
module Foo4342 =
    let foo: Foo4342 = Foo4342.Foo Foo4341.foo
