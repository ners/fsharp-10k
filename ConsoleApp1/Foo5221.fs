namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5221 = Foo of Foo5220 | Bar

[<RequireQualifiedAccess>]
module Foo5221 =
    let foo: Foo5221 = Foo5221.Foo Foo5220.foo
