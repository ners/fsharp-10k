namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9879 = Foo of Foo9878 | Bar

[<RequireQualifiedAccess>]
module Foo9879 =
    let foo: Foo9879 = Foo9879.Foo Foo9878.foo
