namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9993 = Foo of Foo9992 | Bar

[<RequireQualifiedAccess>]
module Foo9993 =
    let foo: Foo9993 = Foo9993.Foo Foo9992.foo
