namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4556 = Foo of Foo4555 | Bar

[<RequireQualifiedAccess>]
module Foo4556 =
    let foo: Foo4556 = Foo4556.Foo Foo4555.foo
