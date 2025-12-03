namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8117 = Foo of Foo8116 | Bar

[<RequireQualifiedAccess>]
module Foo8117 =
    let foo: Foo8117 = Foo8117.Foo Foo8116.foo
