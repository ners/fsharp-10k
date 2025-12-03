namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9963 = Foo of Foo9962 | Bar

[<RequireQualifiedAccess>]
module Foo9963 =
    let foo: Foo9963 = Foo9963.Foo Foo9962.foo
