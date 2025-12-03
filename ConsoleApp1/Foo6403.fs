namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6403 = Foo of Foo6402 | Bar

[<RequireQualifiedAccess>]
module Foo6403 =
    let foo: Foo6403 = Foo6403.Foo Foo6402.foo
