namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4558 = Foo of Foo4557 | Bar

[<RequireQualifiedAccess>]
module Foo4558 =
    let foo: Foo4558 = Foo4558.Foo Foo4557.foo
