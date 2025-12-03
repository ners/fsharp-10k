namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6091 = Foo of Foo6090 | Bar

[<RequireQualifiedAccess>]
module Foo6091 =
    let foo: Foo6091 = Foo6091.Foo Foo6090.foo
