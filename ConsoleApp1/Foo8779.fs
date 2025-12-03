namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8779 = Foo of Foo8778 | Bar

[<RequireQualifiedAccess>]
module Foo8779 =
    let foo: Foo8779 = Foo8779.Foo Foo8778.foo
