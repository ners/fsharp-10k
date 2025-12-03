namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9748 = Foo of Foo9747 | Bar

[<RequireQualifiedAccess>]
module Foo9748 =
    let foo: Foo9748 = Foo9748.Foo Foo9747.foo
