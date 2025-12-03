namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9777 = Foo of Foo9776 | Bar

[<RequireQualifiedAccess>]
module Foo9777 =
    let foo: Foo9777 = Foo9777.Foo Foo9776.foo
