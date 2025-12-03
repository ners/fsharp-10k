namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8158 = Foo of Foo8157 | Bar

[<RequireQualifiedAccess>]
module Foo8158 =
    let foo: Foo8158 = Foo8158.Foo Foo8157.foo
