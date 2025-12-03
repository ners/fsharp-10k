namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8031 = Foo of Foo8030 | Bar

[<RequireQualifiedAccess>]
module Foo8031 =
    let foo: Foo8031 = Foo8031.Foo Foo8030.foo
