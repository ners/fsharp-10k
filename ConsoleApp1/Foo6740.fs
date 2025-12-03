namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6740 = Foo of Foo6739 | Bar

[<RequireQualifiedAccess>]
module Foo6740 =
    let foo: Foo6740 = Foo6740.Foo Foo6739.foo
