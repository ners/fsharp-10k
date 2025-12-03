namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo53 = Foo of Foo52 | Bar

[<RequireQualifiedAccess>]
module Foo53 =
    let foo: Foo53 = Foo53.Foo Foo52.foo
