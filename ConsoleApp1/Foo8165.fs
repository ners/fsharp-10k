namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8165 = Foo of Foo8164 | Bar

[<RequireQualifiedAccess>]
module Foo8165 =
    let foo: Foo8165 = Foo8165.Foo Foo8164.foo
