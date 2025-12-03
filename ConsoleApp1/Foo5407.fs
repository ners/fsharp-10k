namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5407 = Foo of Foo5406 | Bar

[<RequireQualifiedAccess>]
module Foo5407 =
    let foo: Foo5407 = Foo5407.Foo Foo5406.foo
