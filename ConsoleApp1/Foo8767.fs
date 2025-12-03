namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8767 = Foo of Foo8766 | Bar

[<RequireQualifiedAccess>]
module Foo8767 =
    let foo: Foo8767 = Foo8767.Foo Foo8766.foo
