namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1922 = Foo of Foo1921 | Bar

[<RequireQualifiedAccess>]
module Foo1922 =
    let foo: Foo1922 = Foo1922.Foo Foo1921.foo
