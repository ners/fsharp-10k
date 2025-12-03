namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9652 = Foo of Foo9651 | Bar

[<RequireQualifiedAccess>]
module Foo9652 =
    let foo: Foo9652 = Foo9652.Foo Foo9651.foo
