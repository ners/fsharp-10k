namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9092 = Foo of Foo9091 | Bar

[<RequireQualifiedAccess>]
module Foo9092 =
    let foo: Foo9092 = Foo9092.Foo Foo9091.foo
