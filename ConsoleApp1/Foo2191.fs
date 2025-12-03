namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2191 = Foo of Foo2190 | Bar

[<RequireQualifiedAccess>]
module Foo2191 =
    let foo: Foo2191 = Foo2191.Foo Foo2190.foo
