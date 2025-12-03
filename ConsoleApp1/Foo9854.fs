namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9854 = Foo of Foo9853 | Bar

[<RequireQualifiedAccess>]
module Foo9854 =
    let foo: Foo9854 = Foo9854.Foo Foo9853.foo
