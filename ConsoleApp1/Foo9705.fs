namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9705 = Foo of Foo9704 | Bar

[<RequireQualifiedAccess>]
module Foo9705 =
    let foo: Foo9705 = Foo9705.Foo Foo9704.foo
