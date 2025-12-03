namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9418 = Foo of Foo9417 | Bar

[<RequireQualifiedAccess>]
module Foo9418 =
    let foo: Foo9418 = Foo9418.Foo Foo9417.foo
