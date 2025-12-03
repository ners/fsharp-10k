namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4779 = Foo of Foo4778 | Bar

[<RequireQualifiedAccess>]
module Foo4779 =
    let foo: Foo4779 = Foo4779.Foo Foo4778.foo
