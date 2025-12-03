namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6588 = Foo of Foo6587 | Bar

[<RequireQualifiedAccess>]
module Foo6588 =
    let foo: Foo6588 = Foo6588.Foo Foo6587.foo
