namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9912 = Foo of Foo9911 | Bar

[<RequireQualifiedAccess>]
module Foo9912 =
    let foo: Foo9912 = Foo9912.Foo Foo9911.foo
