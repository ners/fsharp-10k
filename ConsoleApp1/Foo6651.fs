namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6651 = Foo of Foo6650 | Bar

[<RequireQualifiedAccess>]
module Foo6651 =
    let foo: Foo6651 = Foo6651.Foo Foo6650.foo
