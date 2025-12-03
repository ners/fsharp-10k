namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8977 = Foo of Foo8976 | Bar

[<RequireQualifiedAccess>]
module Foo8977 =
    let foo: Foo8977 = Foo8977.Foo Foo8976.foo
