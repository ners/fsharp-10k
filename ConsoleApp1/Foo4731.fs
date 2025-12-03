namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4731 = Foo of Foo4730 | Bar

[<RequireQualifiedAccess>]
module Foo4731 =
    let foo: Foo4731 = Foo4731.Foo Foo4730.foo
