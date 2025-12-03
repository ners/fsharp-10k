namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4083 = Foo of Foo4082 | Bar

[<RequireQualifiedAccess>]
module Foo4083 =
    let foo: Foo4083 = Foo4083.Foo Foo4082.foo
