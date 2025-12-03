namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4463 = Foo of Foo4462 | Bar

[<RequireQualifiedAccess>]
module Foo4463 =
    let foo: Foo4463 = Foo4463.Foo Foo4462.foo
