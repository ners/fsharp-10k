namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5824 = Foo of Foo5823 | Bar

[<RequireQualifiedAccess>]
module Foo5824 =
    let foo: Foo5824 = Foo5824.Foo Foo5823.foo
