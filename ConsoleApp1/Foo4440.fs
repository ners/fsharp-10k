namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4440 = Foo of Foo4439 | Bar

[<RequireQualifiedAccess>]
module Foo4440 =
    let foo: Foo4440 = Foo4440.Foo Foo4439.foo
