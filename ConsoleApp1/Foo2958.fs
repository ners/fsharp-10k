namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2958 = Foo of Foo2957 | Bar

[<RequireQualifiedAccess>]
module Foo2958 =
    let foo: Foo2958 = Foo2958.Foo Foo2957.foo
