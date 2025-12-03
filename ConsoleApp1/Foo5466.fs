namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5466 = Foo of Foo5465 | Bar

[<RequireQualifiedAccess>]
module Foo5466 =
    let foo: Foo5466 = Foo5466.Foo Foo5465.foo
