namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2900 = Foo of Foo2899 | Bar

[<RequireQualifiedAccess>]
module Foo2900 =
    let foo: Foo2900 = Foo2900.Foo Foo2899.foo
