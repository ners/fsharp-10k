namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8813 = Foo of Foo8812 | Bar

[<RequireQualifiedAccess>]
module Foo8813 =
    let foo: Foo8813 = Foo8813.Foo Foo8812.foo
