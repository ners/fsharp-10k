namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4431 = Foo of Foo4430 | Bar

[<RequireQualifiedAccess>]
module Foo4431 =
    let foo: Foo4431 = Foo4431.Foo Foo4430.foo
