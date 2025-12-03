namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9741 = Foo of Foo9740 | Bar

[<RequireQualifiedAccess>]
module Foo9741 =
    let foo: Foo9741 = Foo9741.Foo Foo9740.foo
