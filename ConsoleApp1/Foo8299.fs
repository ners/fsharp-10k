namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8299 = Foo of Foo8298 | Bar

[<RequireQualifiedAccess>]
module Foo8299 =
    let foo: Foo8299 = Foo8299.Foo Foo8298.foo
