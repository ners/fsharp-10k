namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo983 = Foo of Foo982 | Bar

[<RequireQualifiedAccess>]
module Foo983 =
    let foo: Foo983 = Foo983.Foo Foo982.foo
