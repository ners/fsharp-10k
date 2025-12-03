namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4462 = Foo of Foo4461 | Bar

[<RequireQualifiedAccess>]
module Foo4462 =
    let foo: Foo4462 = Foo4462.Foo Foo4461.foo
