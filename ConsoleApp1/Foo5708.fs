namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5708 = Foo of Foo5707 | Bar

[<RequireQualifiedAccess>]
module Foo5708 =
    let foo: Foo5708 = Foo5708.Foo Foo5707.foo
