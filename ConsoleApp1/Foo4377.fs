namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4377 = Foo of Foo4376 | Bar

[<RequireQualifiedAccess>]
module Foo4377 =
    let foo: Foo4377 = Foo4377.Foo Foo4376.foo
