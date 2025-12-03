namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5685 = Foo of Foo5684 | Bar

[<RequireQualifiedAccess>]
module Foo5685 =
    let foo: Foo5685 = Foo5685.Foo Foo5684.foo
