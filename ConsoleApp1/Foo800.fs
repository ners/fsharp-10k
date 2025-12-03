namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo800 = Foo of Foo799 | Bar

[<RequireQualifiedAccess>]
module Foo800 =
    let foo: Foo800 = Foo800.Foo Foo799.foo
