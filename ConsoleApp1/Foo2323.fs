namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2323 = Foo of Foo2322 | Bar

[<RequireQualifiedAccess>]
module Foo2323 =
    let foo: Foo2323 = Foo2323.Foo Foo2322.foo
