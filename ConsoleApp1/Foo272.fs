namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo272 = Foo of Foo271 | Bar

[<RequireQualifiedAccess>]
module Foo272 =
    let foo: Foo272 = Foo272.Foo Foo271.foo
