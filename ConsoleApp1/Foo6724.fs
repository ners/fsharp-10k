namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6724 = Foo of Foo6723 | Bar

[<RequireQualifiedAccess>]
module Foo6724 =
    let foo: Foo6724 = Foo6724.Foo Foo6723.foo
