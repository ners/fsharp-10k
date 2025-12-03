namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo175 = Foo of Foo174 | Bar

[<RequireQualifiedAccess>]
module Foo175 =
    let foo: Foo175 = Foo175.Foo Foo174.foo
