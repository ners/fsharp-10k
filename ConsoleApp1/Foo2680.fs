namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2680 = Foo of Foo2679 | Bar

[<RequireQualifiedAccess>]
module Foo2680 =
    let foo: Foo2680 = Foo2680.Foo Foo2679.foo
