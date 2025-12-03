namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8030 = Foo of Foo8029 | Bar

[<RequireQualifiedAccess>]
module Foo8030 =
    let foo: Foo8030 = Foo8030.Foo Foo8029.foo
