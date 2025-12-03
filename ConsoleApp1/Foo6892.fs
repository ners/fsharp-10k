namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6892 = Foo of Foo6891 | Bar

[<RequireQualifiedAccess>]
module Foo6892 =
    let foo: Foo6892 = Foo6892.Foo Foo6891.foo
