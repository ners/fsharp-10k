namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5286 = Foo of Foo5285 | Bar

[<RequireQualifiedAccess>]
module Foo5286 =
    let foo: Foo5286 = Foo5286.Foo Foo5285.foo
