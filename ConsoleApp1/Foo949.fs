namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo949 = Foo of Foo948 | Bar

[<RequireQualifiedAccess>]
module Foo949 =
    let foo: Foo949 = Foo949.Foo Foo948.foo
