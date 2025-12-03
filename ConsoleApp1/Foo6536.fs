namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6536 = Foo of Foo6535 | Bar

[<RequireQualifiedAccess>]
module Foo6536 =
    let foo: Foo6536 = Foo6536.Foo Foo6535.foo
