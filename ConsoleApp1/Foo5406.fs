namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5406 = Foo of Foo5405 | Bar

[<RequireQualifiedAccess>]
module Foo5406 =
    let foo: Foo5406 = Foo5406.Foo Foo5405.foo
