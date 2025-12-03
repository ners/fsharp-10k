namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4378 = Foo of Foo4377 | Bar

[<RequireQualifiedAccess>]
module Foo4378 =
    let foo: Foo4378 = Foo4378.Foo Foo4377.foo
