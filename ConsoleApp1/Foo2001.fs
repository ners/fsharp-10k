namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2001 = Foo of Foo2000 | Bar

[<RequireQualifiedAccess>]
module Foo2001 =
    let foo: Foo2001 = Foo2001.Foo Foo2000.foo
