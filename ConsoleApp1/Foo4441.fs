namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4441 = Foo of Foo4440 | Bar

[<RequireQualifiedAccess>]
module Foo4441 =
    let foo: Foo4441 = Foo4441.Foo Foo4440.foo
