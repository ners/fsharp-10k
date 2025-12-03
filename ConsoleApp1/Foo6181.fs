namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6181 = Foo of Foo6180 | Bar

[<RequireQualifiedAccess>]
module Foo6181 =
    let foo: Foo6181 = Foo6181.Foo Foo6180.foo
