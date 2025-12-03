namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5571 = Foo of Foo5570 | Bar

[<RequireQualifiedAccess>]
module Foo5571 =
    let foo: Foo5571 = Foo5571.Foo Foo5570.foo
