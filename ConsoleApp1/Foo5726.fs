namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5726 = Foo of Foo5725 | Bar

[<RequireQualifiedAccess>]
module Foo5726 =
    let foo: Foo5726 = Foo5726.Foo Foo5725.foo
