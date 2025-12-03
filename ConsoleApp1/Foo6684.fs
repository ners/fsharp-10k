namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6684 = Foo of Foo6683 | Bar

[<RequireQualifiedAccess>]
module Foo6684 =
    let foo: Foo6684 = Foo6684.Foo Foo6683.foo
