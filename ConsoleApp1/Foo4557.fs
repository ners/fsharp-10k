namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4557 = Foo of Foo4556 | Bar

[<RequireQualifiedAccess>]
module Foo4557 =
    let foo: Foo4557 = Foo4557.Foo Foo4556.foo
