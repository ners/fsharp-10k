namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8814 = Foo of Foo8813 | Bar

[<RequireQualifiedAccess>]
module Foo8814 =
    let foo: Foo8814 = Foo8814.Foo Foo8813.foo
