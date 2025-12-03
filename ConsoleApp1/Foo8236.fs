namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8236 = Foo of Foo8235 | Bar

[<RequireQualifiedAccess>]
module Foo8236 =
    let foo: Foo8236 = Foo8236.Foo Foo8235.foo
