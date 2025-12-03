namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6896 = Foo of Foo6895 | Bar

[<RequireQualifiedAccess>]
module Foo6896 =
    let foo: Foo6896 = Foo6896.Foo Foo6895.foo
