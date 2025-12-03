namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4548 = Foo of Foo4547 | Bar

[<RequireQualifiedAccess>]
module Foo4548 =
    let foo: Foo4548 = Foo4548.Foo Foo4547.foo
