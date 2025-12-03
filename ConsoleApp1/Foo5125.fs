namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5125 = Foo of Foo5124 | Bar

[<RequireQualifiedAccess>]
module Foo5125 =
    let foo: Foo5125 = Foo5125.Foo Foo5124.foo
