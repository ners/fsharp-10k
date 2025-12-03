namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo984 = Foo of Foo983 | Bar

[<RequireQualifiedAccess>]
module Foo984 =
    let foo: Foo984 = Foo984.Foo Foo983.foo
