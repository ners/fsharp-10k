namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9798 = Foo of Foo9797 | Bar

[<RequireQualifiedAccess>]
module Foo9798 =
    let foo: Foo9798 = Foo9798.Foo Foo9797.foo
