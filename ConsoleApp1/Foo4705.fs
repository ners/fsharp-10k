namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4705 = Foo of Foo4704 | Bar

[<RequireQualifiedAccess>]
module Foo4705 =
    let foo: Foo4705 = Foo4705.Foo Foo4704.foo
