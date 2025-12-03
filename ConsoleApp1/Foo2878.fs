namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2878 = Foo of Foo2877 | Bar

[<RequireQualifiedAccess>]
module Foo2878 =
    let foo: Foo2878 = Foo2878.Foo Foo2877.foo
