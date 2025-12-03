namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6046 = Foo of Foo6045 | Bar

[<RequireQualifiedAccess>]
module Foo6046 =
    let foo: Foo6046 = Foo6046.Foo Foo6045.foo
