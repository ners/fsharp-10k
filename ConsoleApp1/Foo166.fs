namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo166 = Foo of Foo165 | Bar

[<RequireQualifiedAccess>]
module Foo166 =
    let foo: Foo166 = Foo166.Foo Foo165.foo
