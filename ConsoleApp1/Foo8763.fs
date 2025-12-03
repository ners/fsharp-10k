namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8763 = Foo of Foo8762 | Bar

[<RequireQualifiedAccess>]
module Foo8763 =
    let foo: Foo8763 = Foo8763.Foo Foo8762.foo
