namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8140 = Foo of Foo8139 | Bar

[<RequireQualifiedAccess>]
module Foo8140 =
    let foo: Foo8140 = Foo8140.Foo Foo8139.foo
