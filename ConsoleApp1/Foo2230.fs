namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2230 = Foo of Foo2229 | Bar

[<RequireQualifiedAccess>]
module Foo2230 =
    let foo: Foo2230 = Foo2230.Foo Foo2229.foo
