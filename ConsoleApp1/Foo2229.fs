namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2229 = Foo of Foo2228 | Bar

[<RequireQualifiedAccess>]
module Foo2229 =
    let foo: Foo2229 = Foo2229.Foo Foo2228.foo
