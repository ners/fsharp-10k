namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9922 = Foo of Foo9921 | Bar

[<RequireQualifiedAccess>]
module Foo9922 =
    let foo: Foo9922 = Foo9922.Foo Foo9921.foo
