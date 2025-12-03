namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6572 = Foo of Foo6571 | Bar

[<RequireQualifiedAccess>]
module Foo6572 =
    let foo: Foo6572 = Foo6572.Foo Foo6571.foo
