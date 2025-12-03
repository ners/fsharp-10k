namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4345 = Foo of Foo4344 | Bar

[<RequireQualifiedAccess>]
module Foo4345 =
    let foo: Foo4345 = Foo4345.Foo Foo4344.foo
