namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4630 = Foo of Foo4629 | Bar

[<RequireQualifiedAccess>]
module Foo4630 =
    let foo: Foo4630 = Foo4630.Foo Foo4629.foo
