namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2345 = Foo of Foo2344 | Bar

[<RequireQualifiedAccess>]
module Foo2345 =
    let foo: Foo2345 = Foo2345.Foo Foo2344.foo
