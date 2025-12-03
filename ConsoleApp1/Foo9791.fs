namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9791 = Foo of Foo9790 | Bar

[<RequireQualifiedAccess>]
module Foo9791 =
    let foo: Foo9791 = Foo9791.Foo Foo9790.foo
