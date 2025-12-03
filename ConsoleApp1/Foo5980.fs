namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5980 = Foo of Foo5979 | Bar

[<RequireQualifiedAccess>]
module Foo5980 =
    let foo: Foo5980 = Foo5980.Foo Foo5979.foo
