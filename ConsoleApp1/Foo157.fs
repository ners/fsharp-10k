namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo157 = Foo of Foo156 | Bar

[<RequireQualifiedAccess>]
module Foo157 =
    let foo: Foo157 = Foo157.Foo Foo156.foo
