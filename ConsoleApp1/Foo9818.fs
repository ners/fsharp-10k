namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9818 = Foo of Foo9817 | Bar

[<RequireQualifiedAccess>]
module Foo9818 =
    let foo: Foo9818 = Foo9818.Foo Foo9817.foo
