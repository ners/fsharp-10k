namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8235 = Foo of Foo8234 | Bar

[<RequireQualifiedAccess>]
module Foo8235 =
    let foo: Foo8235 = Foo8235.Foo Foo8234.foo
