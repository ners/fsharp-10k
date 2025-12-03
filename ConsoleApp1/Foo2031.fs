namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2031 = Foo of Foo2030 | Bar

[<RequireQualifiedAccess>]
module Foo2031 =
    let foo: Foo2031 = Foo2031.Foo Foo2030.foo
