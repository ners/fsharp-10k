namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8359 = Foo of Foo8358 | Bar

[<RequireQualifiedAccess>]
module Foo8359 =
    let foo: Foo8359 = Foo8359.Foo Foo8358.foo
