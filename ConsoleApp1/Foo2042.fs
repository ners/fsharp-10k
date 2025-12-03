namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2042 = Foo of Foo2041 | Bar

[<RequireQualifiedAccess>]
module Foo2042 =
    let foo: Foo2042 = Foo2042.Foo Foo2041.foo
