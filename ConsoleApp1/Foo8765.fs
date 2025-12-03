namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8765 = Foo of Foo8764 | Bar

[<RequireQualifiedAccess>]
module Foo8765 =
    let foo: Foo8765 = Foo8765.Foo Foo8764.foo
