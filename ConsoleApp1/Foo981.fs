namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo981 = Foo of Foo980 | Bar

[<RequireQualifiedAccess>]
module Foo981 =
    let foo: Foo981 = Foo981.Foo Foo980.foo
