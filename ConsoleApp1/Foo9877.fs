namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9877 = Foo of Foo9876 | Bar

[<RequireQualifiedAccess>]
module Foo9877 =
    let foo: Foo9877 = Foo9877.Foo Foo9876.foo
