namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4599 = Foo of Foo4598 | Bar

[<RequireQualifiedAccess>]
module Foo4599 =
    let foo: Foo4599 = Foo4599.Foo Foo4598.foo
