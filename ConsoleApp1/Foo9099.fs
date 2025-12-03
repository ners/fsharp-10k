namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9099 = Foo of Foo9098 | Bar

[<RequireQualifiedAccess>]
module Foo9099 =
    let foo: Foo9099 = Foo9099.Foo Foo9098.foo
