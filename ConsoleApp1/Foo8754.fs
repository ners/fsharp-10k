namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8754 = Foo of Foo8753 | Bar

[<RequireQualifiedAccess>]
module Foo8754 =
    let foo: Foo8754 = Foo8754.Foo Foo8753.foo
