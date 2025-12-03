namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9782 = Foo of Foo9781 | Bar

[<RequireQualifiedAccess>]
module Foo9782 =
    let foo: Foo9782 = Foo9782.Foo Foo9781.foo
