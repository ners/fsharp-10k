namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6985 = Foo of Foo6984 | Bar

[<RequireQualifiedAccess>]
module Foo6985 =
    let foo: Foo6985 = Foo6985.Foo Foo6984.foo
