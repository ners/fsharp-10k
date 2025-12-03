namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6084 = Foo of Foo6083 | Bar

[<RequireQualifiedAccess>]
module Foo6084 =
    let foo: Foo6084 = Foo6084.Foo Foo6083.foo
