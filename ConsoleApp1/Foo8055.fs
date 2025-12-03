namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8055 = Foo of Foo8054 | Bar

[<RequireQualifiedAccess>]
module Foo8055 =
    let foo: Foo8055 = Foo8055.Foo Foo8054.foo
