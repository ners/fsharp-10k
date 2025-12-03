namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9838 = Foo of Foo9837 | Bar

[<RequireQualifiedAccess>]
module Foo9838 =
    let foo: Foo9838 = Foo9838.Foo Foo9837.foo
