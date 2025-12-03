namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9860 = Foo of Foo9859 | Bar

[<RequireQualifiedAccess>]
module Foo9860 =
    let foo: Foo9860 = Foo9860.Foo Foo9859.foo
