namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8756 = Foo of Foo8755 | Bar

[<RequireQualifiedAccess>]
module Foo8756 =
    let foo: Foo8756 = Foo8756.Foo Foo8755.foo
