namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2162 = Foo of Foo2161 | Bar

[<RequireQualifiedAccess>]
module Foo2162 =
    let foo: Foo2162 = Foo2162.Foo Foo2161.foo
