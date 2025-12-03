namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo909 = Foo of Foo908 | Bar

[<RequireQualifiedAccess>]
module Foo909 =
    let foo: Foo909 = Foo909.Foo Foo908.foo
