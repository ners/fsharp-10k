namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9697 = Foo of Foo9696 | Bar

[<RequireQualifiedAccess>]
module Foo9697 =
    let foo: Foo9697 = Foo9697.Foo Foo9696.foo
