namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9422 = Foo of Foo9421 | Bar

[<RequireQualifiedAccess>]
module Foo9422 =
    let foo: Foo9422 = Foo9422.Foo Foo9421.foo
