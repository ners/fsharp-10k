namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9834 = Foo of Foo9833 | Bar

[<RequireQualifiedAccess>]
module Foo9834 =
    let foo: Foo9834 = Foo9834.Foo Foo9833.foo
