namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6748 = Foo of Foo6747 | Bar

[<RequireQualifiedAccess>]
module Foo6748 =
    let foo: Foo6748 = Foo6748.Foo Foo6747.foo
