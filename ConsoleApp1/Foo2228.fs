namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2228 = Foo of Foo2227 | Bar

[<RequireQualifiedAccess>]
module Foo2228 =
    let foo: Foo2228 = Foo2228.Foo Foo2227.foo
