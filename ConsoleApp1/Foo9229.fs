namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9229 = Foo of Foo9228 | Bar

[<RequireQualifiedAccess>]
module Foo9229 =
    let foo: Foo9229 = Foo9229.Foo Foo9228.foo
