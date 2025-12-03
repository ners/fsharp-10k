namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9062 = Foo of Foo9061 | Bar

[<RequireQualifiedAccess>]
module Foo9062 =
    let foo: Foo9062 = Foo9062.Foo Foo9061.foo
