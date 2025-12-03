namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4317 = Foo of Foo4316 | Bar

[<RequireQualifiedAccess>]
module Foo4317 =
    let foo: Foo4317 = Foo4317.Foo Foo4316.foo
