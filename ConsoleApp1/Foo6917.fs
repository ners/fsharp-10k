namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6917 = Foo of Foo6916 | Bar

[<RequireQualifiedAccess>]
module Foo6917 =
    let foo: Foo6917 = Foo6917.Foo Foo6916.foo
