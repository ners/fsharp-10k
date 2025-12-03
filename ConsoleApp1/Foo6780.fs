namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6780 = Foo of Foo6779 | Bar

[<RequireQualifiedAccess>]
module Foo6780 =
    let foo: Foo6780 = Foo6780.Foo Foo6779.foo
