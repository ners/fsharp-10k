namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2777 = Foo of Foo2776 | Bar

[<RequireQualifiedAccess>]
module Foo2777 =
    let foo: Foo2777 = Foo2777.Foo Foo2776.foo
