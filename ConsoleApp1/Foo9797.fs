namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9797 = Foo of Foo9796 | Bar

[<RequireQualifiedAccess>]
module Foo9797 =
    let foo: Foo9797 = Foo9797.Foo Foo9796.foo
