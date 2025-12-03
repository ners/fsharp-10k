namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4486 = Foo of Foo4485 | Bar

[<RequireQualifiedAccess>]
module Foo4486 =
    let foo: Foo4486 = Foo4486.Foo Foo4485.foo
