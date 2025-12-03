namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6959 = Foo of Foo6958 | Bar

[<RequireQualifiedAccess>]
module Foo6959 =
    let foo: Foo6959 = Foo6959.Foo Foo6958.foo
