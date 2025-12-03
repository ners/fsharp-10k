namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2913 = Foo of Foo2912 | Bar

[<RequireQualifiedAccess>]
module Foo2913 =
    let foo: Foo2913 = Foo2913.Foo Foo2912.foo
