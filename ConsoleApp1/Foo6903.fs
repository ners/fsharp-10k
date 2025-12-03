namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6903 = Foo of Foo6902 | Bar

[<RequireQualifiedAccess>]
module Foo6903 =
    let foo: Foo6903 = Foo6903.Foo Foo6902.foo
