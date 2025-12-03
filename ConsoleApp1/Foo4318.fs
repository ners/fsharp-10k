namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4318 = Foo of Foo4317 | Bar

[<RequireQualifiedAccess>]
module Foo4318 =
    let foo: Foo4318 = Foo4318.Foo Foo4317.foo
