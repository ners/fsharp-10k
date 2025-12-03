namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4778 = Foo of Foo4777 | Bar

[<RequireQualifiedAccess>]
module Foo4778 =
    let foo: Foo4778 = Foo4778.Foo Foo4777.foo
