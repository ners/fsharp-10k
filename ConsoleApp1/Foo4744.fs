namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4744 = Foo of Foo4743 | Bar

[<RequireQualifiedAccess>]
module Foo4744 =
    let foo: Foo4744 = Foo4744.Foo Foo4743.foo
