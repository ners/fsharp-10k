namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4562 = Foo of Foo4561 | Bar

[<RequireQualifiedAccess>]
module Foo4562 =
    let foo: Foo4562 = Foo4562.Foo Foo4561.foo
