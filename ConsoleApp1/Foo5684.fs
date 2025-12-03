namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5684 = Foo of Foo5683 | Bar

[<RequireQualifiedAccess>]
module Foo5684 =
    let foo: Foo5684 = Foo5684.Foo Foo5683.foo
