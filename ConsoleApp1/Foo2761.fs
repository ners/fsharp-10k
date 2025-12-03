namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2761 = Foo of Foo2760 | Bar

[<RequireQualifiedAccess>]
module Foo2761 =
    let foo: Foo2761 = Foo2761.Foo Foo2760.foo
