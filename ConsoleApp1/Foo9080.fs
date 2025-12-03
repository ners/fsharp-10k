namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9080 = Foo of Foo9079 | Bar

[<RequireQualifiedAccess>]
module Foo9080 =
    let foo: Foo9080 = Foo9080.Foo Foo9079.foo
