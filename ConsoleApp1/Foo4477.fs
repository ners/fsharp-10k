namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4477 = Foo of Foo4476 | Bar

[<RequireQualifiedAccess>]
module Foo4477 =
    let foo: Foo4477 = Foo4477.Foo Foo4476.foo
