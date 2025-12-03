namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8403 = Foo of Foo8402 | Bar

[<RequireQualifiedAccess>]
module Foo8403 =
    let foo: Foo8403 = Foo8403.Foo Foo8402.foo
