namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6435 = Foo of Foo6434 | Bar

[<RequireQualifiedAccess>]
module Foo6435 =
    let foo: Foo6435 = Foo6435.Foo Foo6434.foo
