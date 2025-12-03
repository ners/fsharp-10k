namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8964 = Foo of Foo8963 | Bar

[<RequireQualifiedAccess>]
module Foo8964 =
    let foo: Foo8964 = Foo8964.Foo Foo8963.foo
