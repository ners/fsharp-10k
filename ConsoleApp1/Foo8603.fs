namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8603 = Foo of Foo8602 | Bar

[<RequireQualifiedAccess>]
module Foo8603 =
    let foo: Foo8603 = Foo8603.Foo Foo8602.foo
