namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4132 = Foo of Foo4131 | Bar

[<RequireQualifiedAccess>]
module Foo4132 =
    let foo: Foo4132 = Foo4132.Foo Foo4131.foo
