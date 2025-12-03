namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6654 = Foo of Foo6653 | Bar

[<RequireQualifiedAccess>]
module Foo6654 =
    let foo: Foo6654 = Foo6654.Foo Foo6653.foo
