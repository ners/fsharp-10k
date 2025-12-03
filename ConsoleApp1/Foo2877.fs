namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2877 = Foo of Foo2876 | Bar

[<RequireQualifiedAccess>]
module Foo2877 =
    let foo: Foo2877 = Foo2877.Foo Foo2876.foo
