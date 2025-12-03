namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8887 = Foo of Foo8886 | Bar

[<RequireQualifiedAccess>]
module Foo8887 =
    let foo: Foo8887 = Foo8887.Foo Foo8886.foo
