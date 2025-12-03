namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8766 = Foo of Foo8765 | Bar

[<RequireQualifiedAccess>]
module Foo8766 =
    let foo: Foo8766 = Foo8766.Foo Foo8765.foo
