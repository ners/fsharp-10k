namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6072 = Foo of Foo6071 | Bar

[<RequireQualifiedAccess>]
module Foo6072 =
    let foo: Foo6072 = Foo6072.Foo Foo6071.foo
