namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8639 = Foo of Foo8638 | Bar

[<RequireQualifiedAccess>]
module Foo8639 =
    let foo: Foo8639 = Foo8639.Foo Foo8638.foo
