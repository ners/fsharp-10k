namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9873 = Foo of Foo9872 | Bar

[<RequireQualifiedAccess>]
module Foo9873 =
    let foo: Foo9873 = Foo9873.Foo Foo9872.foo
