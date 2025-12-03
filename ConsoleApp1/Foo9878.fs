namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9878 = Foo of Foo9877 | Bar

[<RequireQualifiedAccess>]
module Foo9878 =
    let foo: Foo9878 = Foo9878.Foo Foo9877.foo
