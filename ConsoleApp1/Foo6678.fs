namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6678 = Foo of Foo6677 | Bar

[<RequireQualifiedAccess>]
module Foo6678 =
    let foo: Foo6678 = Foo6678.Foo Foo6677.foo
