namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6781 = Foo of Foo6780 | Bar

[<RequireQualifiedAccess>]
module Foo6781 =
    let foo: Foo6781 = Foo6781.Foo Foo6780.foo
