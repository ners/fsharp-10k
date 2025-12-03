namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8972 = Foo of Foo8971 | Bar

[<RequireQualifiedAccess>]
module Foo8972 =
    let foo: Foo8972 = Foo8972.Foo Foo8971.foo
