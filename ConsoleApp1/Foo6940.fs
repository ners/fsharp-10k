namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6940 = Foo of Foo6939 | Bar

[<RequireQualifiedAccess>]
module Foo6940 =
    let foo: Foo6940 = Foo6940.Foo Foo6939.foo
