namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2751 = Foo of Foo2750 | Bar

[<RequireQualifiedAccess>]
module Foo2751 =
    let foo: Foo2751 = Foo2751.Foo Foo2750.foo
