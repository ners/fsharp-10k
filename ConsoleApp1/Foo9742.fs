namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9742 = Foo of Foo9741 | Bar

[<RequireQualifiedAccess>]
module Foo9742 =
    let foo: Foo9742 = Foo9742.Foo Foo9741.foo
