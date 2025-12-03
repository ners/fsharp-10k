namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6720 = Foo of Foo6719 | Bar

[<RequireQualifiedAccess>]
module Foo6720 =
    let foo: Foo6720 = Foo6720.Foo Foo6719.foo
