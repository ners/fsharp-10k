namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4059 = Foo of Foo4058 | Bar

[<RequireQualifiedAccess>]
module Foo4059 =
    let foo: Foo4059 = Foo4059.Foo Foo4058.foo
