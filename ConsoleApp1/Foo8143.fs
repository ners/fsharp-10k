namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8143 = Foo of Foo8142 | Bar

[<RequireQualifiedAccess>]
module Foo8143 =
    let foo: Foo8143 = Foo8143.Foo Foo8142.foo
