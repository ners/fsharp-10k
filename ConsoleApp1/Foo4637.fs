namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4637 = Foo of Foo4636 | Bar

[<RequireQualifiedAccess>]
module Foo4637 =
    let foo: Foo4637 = Foo4637.Foo Foo4636.foo
