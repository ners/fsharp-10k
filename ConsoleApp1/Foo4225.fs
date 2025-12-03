namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4225 = Foo of Foo4224 | Bar

[<RequireQualifiedAccess>]
module Foo4225 =
    let foo: Foo4225 = Foo4225.Foo Foo4224.foo
