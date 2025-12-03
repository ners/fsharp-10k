namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6939 = Foo of Foo6938 | Bar

[<RequireQualifiedAccess>]
module Foo6939 =
    let foo: Foo6939 = Foo6939.Foo Foo6938.foo
