namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6583 = Foo of Foo6582 | Bar

[<RequireQualifiedAccess>]
module Foo6583 =
    let foo: Foo6583 = Foo6583.Foo Foo6582.foo
