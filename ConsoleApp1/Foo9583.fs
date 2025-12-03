namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9583 = Foo of Foo9582 | Bar

[<RequireQualifiedAccess>]
module Foo9583 =
    let foo: Foo9583 = Foo9583.Foo Foo9582.foo
