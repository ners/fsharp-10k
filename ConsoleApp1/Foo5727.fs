namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5727 = Foo of Foo5726 | Bar

[<RequireQualifiedAccess>]
module Foo5727 =
    let foo: Foo5727 = Foo5727.Foo Foo5726.foo
