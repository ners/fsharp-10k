namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5560 = Foo of Foo5559 | Bar

[<RequireQualifiedAccess>]
module Foo5560 =
    let foo: Foo5560 = Foo5560.Foo Foo5559.foo
