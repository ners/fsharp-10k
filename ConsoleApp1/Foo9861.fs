namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9861 = Foo of Foo9860 | Bar

[<RequireQualifiedAccess>]
module Foo9861 =
    let foo: Foo9861 = Foo9861.Foo Foo9860.foo
