namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2575 = Foo of Foo2574 | Bar

[<RequireQualifiedAccess>]
module Foo2575 =
    let foo: Foo2575 = Foo2575.Foo Foo2574.foo
