namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2207 = Foo of Foo2206 | Bar

[<RequireQualifiedAccess>]
module Foo2207 =
    let foo: Foo2207 = Foo2207.Foo Foo2206.foo
