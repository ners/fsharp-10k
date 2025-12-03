namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6899 = Foo of Foo6898 | Bar

[<RequireQualifiedAccess>]
module Foo6899 =
    let foo: Foo6899 = Foo6899.Foo Foo6898.foo
