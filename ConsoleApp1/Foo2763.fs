namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2763 = Foo of Foo2762 | Bar

[<RequireQualifiedAccess>]
module Foo2763 =
    let foo: Foo2763 = Foo2763.Foo Foo2762.foo
