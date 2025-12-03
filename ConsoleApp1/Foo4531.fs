namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4531 = Foo of Foo4530 | Bar

[<RequireQualifiedAccess>]
module Foo4531 =
    let foo: Foo4531 = Foo4531.Foo Foo4530.foo
