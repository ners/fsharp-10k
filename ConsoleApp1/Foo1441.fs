namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1441 = Foo of Foo1440 | Bar

[<RequireQualifiedAccess>]
module Foo1441 =
    let foo: Foo1441 = Foo1441.Foo Foo1440.foo
