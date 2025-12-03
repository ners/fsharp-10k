namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6434 = Foo of Foo6433 | Bar

[<RequireQualifiedAccess>]
module Foo6434 =
    let foo: Foo6434 = Foo6434.Foo Foo6433.foo
