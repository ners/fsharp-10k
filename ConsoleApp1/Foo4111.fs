namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4111 = Foo of Foo4110 | Bar

[<RequireQualifiedAccess>]
module Foo4111 =
    let foo: Foo4111 = Foo4111.Foo Foo4110.foo
