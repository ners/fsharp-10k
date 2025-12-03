namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8402 = Foo of Foo8401 | Bar

[<RequireQualifiedAccess>]
module Foo8402 =
    let foo: Foo8402 = Foo8402.Foo Foo8401.foo
