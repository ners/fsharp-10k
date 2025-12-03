namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9063 = Foo of Foo9062 | Bar

[<RequireQualifiedAccess>]
module Foo9063 =
    let foo: Foo9063 = Foo9063.Foo Foo9062.foo
