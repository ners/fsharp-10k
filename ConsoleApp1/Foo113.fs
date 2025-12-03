namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo113 = Foo of Foo112 | Bar

[<RequireQualifiedAccess>]
module Foo113 =
    let foo: Foo113 = Foo113.Foo Foo112.foo
