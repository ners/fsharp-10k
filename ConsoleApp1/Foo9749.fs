namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9749 = Foo of Foo9748 | Bar

[<RequireQualifiedAccess>]
module Foo9749 =
    let foo: Foo9749 = Foo9749.Foo Foo9748.foo
