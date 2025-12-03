namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2214 = Foo of Foo2213 | Bar

[<RequireQualifiedAccess>]
module Foo2214 =
    let foo: Foo2214 = Foo2214.Foo Foo2213.foo
