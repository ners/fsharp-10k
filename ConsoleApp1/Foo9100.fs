namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9100 = Foo of Foo9099 | Bar

[<RequireQualifiedAccess>]
module Foo9100 =
    let foo: Foo9100 = Foo9100.Foo Foo9099.foo
