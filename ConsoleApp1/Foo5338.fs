namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5338 = Foo of Foo5337 | Bar

[<RequireQualifiedAccess>]
module Foo5338 =
    let foo: Foo5338 = Foo5338.Foo Foo5337.foo
