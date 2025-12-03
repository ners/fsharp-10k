namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4131 = Foo of Foo4130 | Bar

[<RequireQualifiedAccess>]
module Foo4131 =
    let foo: Foo4131 = Foo4131.Foo Foo4130.foo
