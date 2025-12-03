namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo156 = Foo of Foo155 | Bar

[<RequireQualifiedAccess>]
module Foo156 =
    let foo: Foo156 = Foo156.Foo Foo155.foo
