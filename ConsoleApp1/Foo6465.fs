namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6465 = Foo of Foo6464 | Bar

[<RequireQualifiedAccess>]
module Foo6465 =
    let foo: Foo6465 = Foo6465.Foo Foo6464.foo
