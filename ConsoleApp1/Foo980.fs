namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo980 = Foo of Foo979 | Bar

[<RequireQualifiedAccess>]
module Foo980 =
    let foo: Foo980 = Foo980.Foo Foo979.foo
