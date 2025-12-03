namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6267 = Foo of Foo6266 | Bar

[<RequireQualifiedAccess>]
module Foo6267 =
    let foo: Foo6267 = Foo6267.Foo Foo6266.foo
