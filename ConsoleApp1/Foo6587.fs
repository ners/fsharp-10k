namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6587 = Foo of Foo6586 | Bar

[<RequireQualifiedAccess>]
module Foo6587 =
    let foo: Foo6587 = Foo6587.Foo Foo6586.foo
