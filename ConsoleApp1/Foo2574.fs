namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2574 = Foo of Foo2573 | Bar

[<RequireQualifiedAccess>]
module Foo2574 =
    let foo: Foo2574 = Foo2574.Foo Foo2573.foo
