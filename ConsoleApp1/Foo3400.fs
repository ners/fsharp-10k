namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3400 = Foo of Foo3399 | Bar

[<RequireQualifiedAccess>]
module Foo3400 =
    let foo: Foo3400 = Foo3400.Foo Foo3399.foo
