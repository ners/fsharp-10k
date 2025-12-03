namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6886 = Foo of Foo6885 | Bar

[<RequireQualifiedAccess>]
module Foo6886 =
    let foo: Foo6886 = Foo6886.Foo Foo6885.foo
