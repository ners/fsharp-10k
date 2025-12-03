namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6945 = Foo of Foo6944 | Bar

[<RequireQualifiedAccess>]
module Foo6945 =
    let foo: Foo6945 = Foo6945.Foo Foo6944.foo
