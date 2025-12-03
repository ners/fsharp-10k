namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5992 = Foo of Foo5991 | Bar

[<RequireQualifiedAccess>]
module Foo5992 =
    let foo: Foo5992 = Foo5992.Foo Foo5991.foo
