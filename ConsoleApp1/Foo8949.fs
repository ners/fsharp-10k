namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8949 = Foo of Foo8948 | Bar

[<RequireQualifiedAccess>]
module Foo8949 =
    let foo: Foo8949 = Foo8949.Foo Foo8948.foo
