namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9573 = Foo of Foo9572 | Bar

[<RequireQualifiedAccess>]
module Foo9573 =
    let foo: Foo9573 = Foo9573.Foo Foo9572.foo
