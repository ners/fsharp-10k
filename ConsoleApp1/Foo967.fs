namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo967 = Foo of Foo966 | Bar

[<RequireQualifiedAccess>]
module Foo967 =
    let foo: Foo967 = Foo967.Foo Foo966.foo
