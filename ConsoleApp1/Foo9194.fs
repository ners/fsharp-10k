namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9194 = Foo of Foo9193 | Bar

[<RequireQualifiedAccess>]
module Foo9194 =
    let foo: Foo9194 = Foo9194.Foo Foo9193.foo
