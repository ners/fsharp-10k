namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4097 = Foo of Foo4096 | Bar

[<RequireQualifiedAccess>]
module Foo4097 =
    let foo: Foo4097 = Foo4097.Foo Foo4096.foo
