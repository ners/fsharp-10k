namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6149 = Foo of Foo6148 | Bar

[<RequireQualifiedAccess>]
module Foo6149 =
    let foo: Foo6149 = Foo6149.Foo Foo6148.foo
