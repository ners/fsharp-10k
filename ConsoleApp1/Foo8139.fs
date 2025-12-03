namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8139 = Foo of Foo8138 | Bar

[<RequireQualifiedAccess>]
module Foo8139 =
    let foo: Foo8139 = Foo8139.Foo Foo8138.foo
