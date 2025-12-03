namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5287 = Foo of Foo5286 | Bar

[<RequireQualifiedAccess>]
module Foo5287 =
    let foo: Foo5287 = Foo5287.Foo Foo5286.foo
