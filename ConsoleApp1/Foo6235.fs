namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6235 = Foo of Foo6234 | Bar

[<RequireQualifiedAccess>]
module Foo6235 =
    let foo: Foo6235 = Foo6235.Foo Foo6234.foo
