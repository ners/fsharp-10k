namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4426 = Foo of Foo4425 | Bar

[<RequireQualifiedAccess>]
module Foo4426 =
    let foo: Foo4426 = Foo4426.Foo Foo4425.foo
