namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2034 = Foo of Foo2033 | Bar

[<RequireQualifiedAccess>]
module Foo2034 =
    let foo: Foo2034 = Foo2034.Foo Foo2033.foo
