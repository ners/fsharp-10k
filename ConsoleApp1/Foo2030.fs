namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2030 = Foo of Foo2029 | Bar

[<RequireQualifiedAccess>]
module Foo2030 =
    let foo: Foo2030 = Foo2030.Foo Foo2029.foo
