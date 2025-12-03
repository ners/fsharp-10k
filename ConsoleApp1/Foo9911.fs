namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9911 = Foo of Foo9910 | Bar

[<RequireQualifiedAccess>]
module Foo9911 =
    let foo: Foo9911 = Foo9911.Foo Foo9910.foo
