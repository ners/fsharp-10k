namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5481 = Foo of Foo5480 | Bar

[<RequireQualifiedAccess>]
module Foo5481 =
    let foo: Foo5481 = Foo5481.Foo Foo5480.foo
