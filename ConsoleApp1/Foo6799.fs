namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6799 = Foo of Foo6798 | Bar

[<RequireQualifiedAccess>]
module Foo6799 =
    let foo: Foo6799 = Foo6799.Foo Foo6798.foo
