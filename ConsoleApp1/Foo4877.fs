namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4877 = Foo of Foo4876 | Bar

[<RequireQualifiedAccess>]
module Foo4877 =
    let foo: Foo4877 = Foo4877.Foo Foo4876.foo
