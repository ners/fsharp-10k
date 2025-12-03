namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2163 = Foo of Foo2162 | Bar

[<RequireQualifiedAccess>]
module Foo2163 =
    let foo: Foo2163 = Foo2163.Foo Foo2162.foo
