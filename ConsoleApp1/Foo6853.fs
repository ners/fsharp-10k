namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6853 = Foo of Foo6852 | Bar

[<RequireQualifiedAccess>]
module Foo6853 =
    let foo: Foo6853 = Foo6853.Foo Foo6852.foo
