namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5337 = Foo of Foo5336 | Bar

[<RequireQualifiedAccess>]
module Foo5337 =
    let foo: Foo5337 = Foo5337.Foo Foo5336.foo
