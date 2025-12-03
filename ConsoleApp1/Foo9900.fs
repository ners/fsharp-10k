namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9900 = Foo of Foo9899 | Bar

[<RequireQualifiedAccess>]
module Foo9900 =
    let foo: Foo9900 = Foo9900.Foo Foo9899.foo
