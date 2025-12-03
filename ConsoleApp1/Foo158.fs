namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo158 = Foo of Foo157 | Bar

[<RequireQualifiedAccess>]
module Foo158 =
    let foo: Foo158 = Foo158.Foo Foo157.foo
