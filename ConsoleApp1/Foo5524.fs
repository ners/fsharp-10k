namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5524 = Foo of Foo5523 | Bar

[<RequireQualifiedAccess>]
module Foo5524 =
    let foo: Foo5524 = Foo5524.Foo Foo5523.foo
