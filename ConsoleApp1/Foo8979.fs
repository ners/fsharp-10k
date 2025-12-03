namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8979 = Foo of Foo8978 | Bar

[<RequireQualifiedAccess>]
module Foo8979 =
    let foo: Foo8979 = Foo8979.Foo Foo8978.foo
