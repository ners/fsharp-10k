namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2188 = Foo of Foo2187 | Bar

[<RequireQualifiedAccess>]
module Foo2188 =
    let foo: Foo2188 = Foo2188.Foo Foo2187.foo
