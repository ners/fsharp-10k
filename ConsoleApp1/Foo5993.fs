namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5993 = Foo of Foo5992 | Bar

[<RequireQualifiedAccess>]
module Foo5993 =
    let foo: Foo5993 = Foo5993.Foo Foo5992.foo
