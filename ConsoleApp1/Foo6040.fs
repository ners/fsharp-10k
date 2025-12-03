namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6040 = Foo of Foo6039 | Bar

[<RequireQualifiedAccess>]
module Foo6040 =
    let foo: Foo6040 = Foo6040.Foo Foo6039.foo
