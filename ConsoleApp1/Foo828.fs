namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo828 = Foo of Foo827 | Bar

[<RequireQualifiedAccess>]
module Foo828 =
    let foo: Foo828 = Foo828.Foo Foo827.foo
