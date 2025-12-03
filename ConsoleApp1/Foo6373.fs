namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6373 = Foo of Foo6372 | Bar

[<RequireQualifiedAccess>]
module Foo6373 =
    let foo: Foo6373 = Foo6373.Foo Foo6372.foo
