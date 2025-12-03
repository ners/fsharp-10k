namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5707 = Foo of Foo5706 | Bar

[<RequireQualifiedAccess>]
module Foo5707 =
    let foo: Foo5707 = Foo5707.Foo Foo5706.foo
