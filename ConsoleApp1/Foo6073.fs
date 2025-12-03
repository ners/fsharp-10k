namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6073 = Foo of Foo6072 | Bar

[<RequireQualifiedAccess>]
module Foo6073 =
    let foo: Foo6073 = Foo6073.Foo Foo6072.foo
