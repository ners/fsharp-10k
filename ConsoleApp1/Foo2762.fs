namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2762 = Foo of Foo2761 | Bar

[<RequireQualifiedAccess>]
module Foo2762 =
    let foo: Foo2762 = Foo2762.Foo Foo2761.foo
