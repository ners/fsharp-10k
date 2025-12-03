namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9810 = Foo of Foo9809 | Bar

[<RequireQualifiedAccess>]
module Foo9810 =
    let foo: Foo9810 = Foo9810.Foo Foo9809.foo
