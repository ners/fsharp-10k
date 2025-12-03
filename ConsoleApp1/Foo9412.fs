namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9412 = Foo of Foo9411 | Bar

[<RequireQualifiedAccess>]
module Foo9412 =
    let foo: Foo9412 = Foo9412.Foo Foo9411.foo
