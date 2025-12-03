namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9614 = Foo of Foo9613 | Bar

[<RequireQualifiedAccess>]
module Foo9614 =
    let foo: Foo9614 = Foo9614.Foo Foo9613.foo
